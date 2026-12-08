// Copyright (c) 2026 Tabito's Works
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using NaimitsuVault.Models;
using NaimitsuVault.Repositories;
using NaimitsuVault.Services;

namespace NaimitsuVault.Tests;

/// <summary>
/// Pre-unlock authentication failures (TC-AL-38..42). A failure on the lock screen is checked
/// against every vault, so with two or more vaults it cannot be tied to one (several may even share a
/// password): it is written to the vault unlocked next as AuthFailedBeforeUnlock (0x4002). With a
/// single vault it can only have targeted that vault and is written as a plain AuthFailed (0x4000).
/// Rows written before this change (AuthFailed with a {"pre_auth":true} Payload) are shown as
/// recorded, because how many vaults existed then is unknown.
/// No locale is loaded in this test process, so summaries are asserted by their bracketed key.
/// </summary>
public sealed class AuditLogPreAuthFailureTests
{
    private static (TestDb db, AppSession session, AuditLogService service, AuditLogRepository repo) BuildService()
    {
        var db      = TestDb.Create();
        var session = new AppSession();
        var crypto  = new IdentityCryptoService();
        var repo    = new AuditLogRepository(db.Factory);
        var secrets = new SecretRepository(db.Factory);
        var files   = new StoredFileRepository(db.Factory, crypto, NullLogger<StoredFileRepository>.Instance);
        var service = new AuditLogService(repo, crypto, secrets, files);
        return (db, session, service, repo);
    }

    private static async Task<List<AuditLog>> ReadAllAsync(TestDb db)
    {
        await using var ctx = db.Factory.CreateDbContext();
        return await ctx.AuditLogs.ToListAsync(TestContext.Current.CancellationToken);
    }

    // ── TC-AL-38 ─────────────────────────────────────────────────────────────
    // Two or more vaults: the count is written as AuthFailedBeforeUnlock rows, no Payload, warning level.

    [Fact]
    public async Task FlushPreAuthFailures_VaultNotIdentified_WritesAuthFailedBeforeUnlock()
    {
        var (db, session, service, _) = BuildService();
        using (db)
        {
            session.SetKey(new byte[32]);
            await service.FlushPreAuthFailuresAsync(2, vaultIdentified: false, TestContext.Current.CancellationToken);

            var rows = await ReadAllAsync(db);
            Assert.Equal(2, rows.Count);
            Assert.All(rows, r =>
            {
                Assert.Equal((int)AuditEventCode.AuthFailedBeforeUnlock, r.EventCode);
                Assert.Equal(1, r.EventLevel);
                Assert.Null(r.Payload);
            });
        }
    }

    // ── TC-AL-39 ─────────────────────────────────────────────────────────────
    // A failure that cannot be tied to a vault is shown with the "before unlock" wording.

    [Fact]
    public async Task VaultNotIdentifiedFailure_IsShownWithBeforeUnlockWording()
    {
        var (db, session, service, _) = BuildService();
        using (db)
        {
            session.SetKey(new byte[32]);
            await service.FlushPreAuthFailuresAsync(1, vaultIdentified: false, TestContext.Current.CancellationToken);

            var item = Assert.Single(await service.GetRecentAsync(10, session.GetKey(), TestContext.Current.CancellationToken));
            Assert.Equal(AuditEventCode.AuthFailedBeforeUnlock, item.EventCode);
            Assert.Contains("AuditLog.AuthenticationFailedBeforeUnlock", item.Summary);
        }
    }

    // ── TC-AL-40 ─────────────────────────────────────────────────────────────
    // A row recorded before this change (AuthFailed + {"pre_auth":true} Payload) is shown as recorded -
    // how many vaults existed at the time is unknown, so "the vault cannot be identified" is not claimed.

    [Fact]
    public async Task LegacyPreAuthAuthFailedRow_IsShownAsRecorded()
    {
        var (db, session, service, repo) = BuildService();
        using (db)
        {
            session.SetKey(new byte[32]);
            var crypto = new IdentityCryptoService();
            await repo.InsertAsync(new AuditLog
            {
                EventCode  = (int)AuditEventCode.AuthFailed,
                EventLevel = 1,
                Payload    = crypto.Encrypt(Encoding.UTF8.GetBytes("{\"pre_auth\":true}"), session.GetKey().Span),
                CreatedAt  = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
            }, TestContext.Current.CancellationToken);

            var item = Assert.Single(await service.GetRecentAsync(10, session.GetKey(), TestContext.Current.CancellationToken));
            Assert.Equal(AuditEventCode.AuthFailed, item.EventCode);
            Assert.Contains("AuditLog.AuthenticationFailed", item.Summary);
            Assert.DoesNotContain("BeforeUnlock", item.Summary);
        }
    }

    // ── TC-AL-41 ─────────────────────────────────────────────────────────────
    // An in-vault failure (AuthFailed with no Payload) keeps the plain "authentication failed" wording.

    [Fact]
    public async Task InVaultAuthFailedRow_KeepsPlainWording()
    {
        var (db, session, service, _) = BuildService();
        using (db)
        {
            session.SetKey(new byte[32]);
            await service.LogAuthFailedAsync(TestContext.Current.CancellationToken);

            var item = Assert.Single(await service.GetRecentAsync(10, session.GetKey(), TestContext.Current.CancellationToken));
            Assert.Equal(AuditEventCode.AuthFailed, item.EventCode);
            Assert.Contains("AuditLog.AuthenticationFailed", item.Summary);
            Assert.DoesNotContain("BeforeUnlock", item.Summary);
        }
    }

    // ── TC-AL-42 ─────────────────────────────────────────────────────────────
    // A single vault: the failures can only have targeted it, so they are written as a plain
    // AuthFailed (no Payload) and shown without the "cannot be identified" wording.

    [Fact]
    public async Task FlushPreAuthFailures_VaultIdentified_WritesPlainAuthFailed()
    {
        var (db, session, service, _) = BuildService();
        using (db)
        {
            session.SetKey(new byte[32]);
            await service.FlushPreAuthFailuresAsync(2, vaultIdentified: true, TestContext.Current.CancellationToken);

            var rows = await ReadAllAsync(db);
            Assert.Equal(2, rows.Count);
            Assert.All(rows, r =>
            {
                Assert.Equal((int)AuditEventCode.AuthFailed, r.EventCode);
                Assert.Null(r.Payload);
            });
            var items = await service.GetRecentAsync(10, session.GetKey(), TestContext.Current.CancellationToken);
            Assert.All(items, i => Assert.DoesNotContain("BeforeUnlock", i.Summary));
        }
    }
}
