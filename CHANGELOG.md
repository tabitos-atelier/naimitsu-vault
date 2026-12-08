# Changelog

Changes that users of Naimitsu Vault can notice, newest version first.

Each version has a `## v<version>` heading that matches its release tag. The release workflow copies
the text under that heading into the GitHub release notes, and fails if the heading is missing.

## v1.0.5

> **Known issue: Smart App Control may block the app for a while after a new release.** The app is not code-signed, so on PCs with Smart App Control turned on, `NaimitsuVault.exe` can be blocked until Windows has evaluated the new file. In our test the app started about an hour after the first attempt. This affects both the installer version and the portable version. PCs with Smart App Control turned off are not affected. See the FAQ for what you can do.

### Fixed

- **Failed unlock attempts were not recorded in the audit log when you then unlocked with Windows Hello.** Wrong master passwords entered on the lock screen are recorded once a vault is unlocked, but this happened only when unlocking with a password or an emergency access code. After a Windows Hello unlock the attempts were never recorded. Likewise, a restore was recorded in the audit log only after the next unlock with a password. Both are now recorded after any unlock.
- **The lock screen popped up in front of the app you were using.** When the app locked automatically while you were working in another app, the master password prompt appeared in front of it, even if Naimitsu Vault was minimized to the taskbar or the notification area. The lock screen now stays where the app was: minimized on the taskbar, in the notification area, or behind the app you are using.
- **Closing the Windows Hello prompt was recorded as a failed unlock.** The audit log also recorded a failure when Windows Hello was unavailable, for example when no fingerprint reader was connected. Now only Windows Hello reaching its retry limit is recorded as a failure.

### Improved

- **The audit log now tells failed attempts on the lock screen apart from other failures when you have two or more vaults.** The password is checked against all vaults, so with two or more of them a wrong master password on the lock screen cannot be tied to one, and it is recorded in the vault you unlock next. It is now shown as "Authentication failed before unlock (the vault cannot be identified)" with its own code, 0x4002. With only one vault, it is recorded as "Authentication failed" as before. The FAQ explains why these entries appear in the vault you opened.
- **The Japanese text now spells katakana words as Windows does.** Words such as フォルダー, ブラウザー, and エディター now end with a long vowel mark, and the file viewer is called ビューアー. This applies to the Japanese user interface, the Cyber Desert theme, and the Japanese documents.

### Changed

- The language file version is now 4, because a message was added. A custom language file made for an earlier version can still be imported: the app shows a version notice and uses the built-in text for the new message.

## v1.0.4

> **Important: update if you use backups.** In v1.0.0 to v1.0.3, a backup could delete other folders inside the backup folder. See the first item under "Fixed".

> **Known issue: Smart App Control may block the app for a while after a new release.** The app is not code-signed, so on PCs with Smart App Control turned on, `NaimitsuVault.exe` can be blocked until Windows has evaluated the new file. In our test the app started about an hour after the first attempt. This affects both the installer version and the portable version. PCs with Smart App Control turned off are not affected. See the FAQ for what you can do.

### Fixed

- **A backup deleted the other folders inside the backup folder.** After a manual backup succeeded, or when the automatic backup ran at exit, the step that removes old backups also deleted every folder directly inside the backup folder whose name was not that of a backup (`Naimitsu_<date>_<time>`), together with its contents. Choosing a folder such as Desktop or Documents as the backup folder could therefore delete the folders in it. Files directly inside the backup folder were not affected. The app now deletes only the backup folders it created itself. See the FAQ if folders have disappeared.
- **After you changed the backup folder or turned automatic backup on, the new folder stayed empty until you edited a vault.** The automatic backup at exit ran only when vault content had changed since the last backup. It now also runs when the backup folder holds no backup yet, for example after switching to a new folder or a new USB drive.
- **After a manual backup failed, the next start said that the automatic backup at the last exit had failed.** That notice now appears only after an automatic backup.
- **On the Secrets and Time Machine pages, the vertical scrollbar appeared away from the right edge of the window.** On the Secrets page it overlapped the buttons at the right end of the form, such as the auto-type button and the password generator button, which made them hard to click. The scrollbar now appears at the right edge of the window, as on the Profile page. In the same way, the scrollbar of the file list on the Gallery page now appears next to the divider of the right pane.

### Improved

- **A failed manual backup now explains what went wrong.** Before, it showed only "An error occurred". The message now says that the backup failed and asks you to check that you can write to the backup folder. The audit log also records the failure now.
- **The audit log now records when the automatic backup at exit fails, or does not run because the backup folder cannot be found.** Before, only successful automatic backups were recorded. A run that is skipped because the folder is missing is recorded only when your vaults changed since the last backup. The next start also shows a notice in that case, as it already did for a failed backup. Your changes are not lost: they are backed up at the next exit when the backup folder is available.
- **The dashboard now tells you when your vaults are not safely backed up.** It shows a warning when automatic backup is not set up, or when the backup folder is on the same physical disk as your vaults, because one disk failure would then lose both. A button opens the settings. When the backup folder cannot be found (for example, an external disk is unplugged), it shows a note that the automatic backup will not run at exit. When the backup folder is in OneDrive on the same disk, it shows a note instead of a warning: the backup can be recovered from OneDrive if the PC fails, but a damaged vault can also be synced, so a backup to another disk is still suggested. Network folders and folders on another disk show nothing.

## v1.0.3

> **Known issue: Smart App Control may block the app for a while after a new release.** The app is not code-signed, so on PCs with Smart App Control turned on, `NaimitsuVault.exe` can be blocked until Windows has evaluated the new file. In our test the app started about an hour after the first attempt. This affects both the installer version and the portable version. PCs with Smart App Control turned off are not affected. See the FAQ for what you can do.

### Fixed

- **A generated password was sometimes shown without the gap after every four characters.** This happened when the generated password contained only one kind of symbol and that symbol occurred two or more times, because the enlarged preview treats such a value as a license key or a passphrase. The password generator now generates another password in that case.

### Improved

- The feature list describes the gaps in the enlarged view, including the values that are shown without gaps.

## v1.0.2

> **Known issue: Smart App Control may block the app for a while after a new release.** The app is not code-signed, so on PCs with Smart App Control turned on, `NaimitsuVault.exe` can be blocked until Windows has evaluated the new file. In our test the app started about an hour after the first attempt. This affects both the installer version and the portable version. PCs with Smart App Control turned off are not affected. See the FAQ for what you can do.

### Fixed

- **Existing vaults could be deleted after an update of the portable version.** If the newly extracted folder had been launched once before it was copied over the existing folder, the app's list of vaults was replaced by an empty one and the first-time setup screen appeared. Completing that setup made the app delete the existing vaults and their internal backup copies, without asking, when it was closed and unlocked again. The app now detects this state at startup and restores the list of vaults automatically, so the usual unlock screen appears.
- **The app no longer deletes vault files it does not recognize.** Files in the `data` folder that the app cannot match to a registered vault are moved to a `data\orphaned_<date>_<time>` folder instead, and the dashboard shows a notice when that happens.
- **A custom language file with malformed curly braces could break a message.** For example, after a restore from a backup had finished, the app could show an error and stay on the restore screen. On import, the app now replaces a text with the built-in one when it contains a curly brace that is not one of the placeholders (`{0}`, `{1}`, …) of the built-in text. This includes an unclosed `{`, an added placeholder, and forms such as `{0:N0}` or `{0,10}`. Language files that are already imported are not checked again; import the file again to apply the check.
- **A copy or the automatic clearing of the clipboard could silently do nothing.** This could happen when another program, such as the Windows clipboard history, was using the clipboard at that moment. A value copied from the app could then stay in the clipboard after the 30 seconds. The app now retries for up to about 0.1 seconds.

### Improved

- The FAQ describes how to update the portable version safely and how to recover on v1.0.1 or earlier.
- The FAQ describes what to do when Smart App Control blocks the app.

### Changed

- The language file version is now 2, because a message was added. A custom language file made for an earlier version can still be imported: the app shows a version notice and uses the built-in text for the new message.

## v1.0.1

> **Known issue: Smart App Control may block the app for a while after a new release.** The app is not code-signed, so on PCs with Smart App Control turned on, `NaimitsuVault.exe` can be blocked until Windows has evaluated the new file. In our test the app started about an hour after the first attempt. This affects both the installer version and the portable version. PCs with Smart App Control turned off are not affected. See the FAQ for what you can do.

### Fixed

- **The bundled libraries were blocked on PCs with Smart App Control turned on, and the app reported "The app's core data is corrupted".** The build process had invalidated the vendor signatures of the bundled libraries. The libraries now ship with their original signatures intact. As a side effect the downloads are smaller (installer: 83.2 MB → 70.1 MB, ZIP: 117 MB → 100 MB).
- **Dates in file names, stored values, and CSV files depended on the Windows regional settings.** On systems whose default calendar is not Gregorian (for example Arabic, Thai, or Persian), the backup folder created by a restore could be treated as the oldest one and removed, and CSV date columns and date-type custom fields could not be read on a PC with different regional settings. These dates are now written in a fixed format.
- The notification bar showed the same text twice when the title and the message were identical.
- The shortcut list was missing `Ctrl+D` (keyboard auto-type) and, on the Profile page, `Ctrl+E` and `Ctrl+S`.
- When the About page fails to open a link in the browser, the message now shows the URL.

### Improved

- **The enlarged password view is split into groups of four characters**, which makes a password easier to read aloud or type by hand. Only the enlarged view changes: the stored value and the copied value are untouched. Values that already contain their own separators are left as they are.
- **Enter now confirms** in the identity confirmation dialog, the emergency access PIN fields, and the master password change fields, when the matching button is enabled.
- When the app fails to start, the log now records the error type and code, which makes the cause easier to identify.
- The FAQ explains what to do when the app does not start on first launch, and when the portable ZIP version does not start from a shortcut.

## v1.0.0

Initial release of Naimitsu Vault, a fully offline, zero-knowledge secret manager for Windows 11.

- **Encrypted file vault with in-memory viewing**: PDFs, images, certificates, and configuration files are stored encrypted with AES-256-GCM and Argon2id, and are displayed from memory without writing plaintext to disk.
- **Image gallery**: images are shared between vault items and deduplicated by content hash.
- **Automatic drafts and side-by-side comparison**: unsaved edits are kept as a draft and can be compared with the saved values.
- **Three-generation Time Machine**: each item keeps three earlier versions, so an accidental overwrite can be undone.
- **Built-in 2FA (TOTP) authenticator**: QR codes can be imported by screen capture, and the codes of the adjacent time windows are shown for clocks that are out of sync.
- **Windows Hello and screen capture protection**: unlock with biometrics or a PIN, and keep the app's windows out of screenshots and recordings.
- **No network use by default**: the app works offline. The optional favicon lookup is turned off unless you enable it.
