using Microsoft.Win32;
using System.Security;

namespace ImageReview;

internal static class UnsavedWarning
{
    private const string Key = @"HKEY_CURRENT_USER\Software\ImageReview";
    private const string Value = "SkipUnsavedWarning";

    public static bool IsEnabled
    {
        get
        {
            try { return Registry.GetValue(Key, Value, null) is not 1; }
            catch (Exception ex) when (ex is SecurityException or UnauthorizedAccessException or IOException)
            {
                return true;
            }
        }
    }

    public static void SetEnabled(bool enabled, IWin32Window owner)
    {
        try { Registry.SetValue(Key, Value, enabled ? 0 : 1, RegistryValueKind.DWord); }
        catch (Exception ex) when (ex is SecurityException or UnauthorizedAccessException or IOException)
        {
            MessageBox.Show(owner, $"未保存の確認設定を保存できませんでした。\n{ex.Message}", "ImageReview");
        }
    }

    public static bool ConfirmDiscard(IWin32Window owner)
    {
        var skip = new TaskDialogVerificationCheckBox("次回から表示しない");
        var discard = new TaskDialogButton("保存せずに閉じる");
        var cancel = TaskDialogButton.Cancel;
        var page = new TaskDialogPage
        {
            Caption = "ImageReview",
            Heading = "未保存の変更があります。保存せずに閉じますか？",
            Verification = skip,
            Buttons = { discard, cancel },
            DefaultButton = cancel
        };
        if (TaskDialog.ShowDialog(owner, page) != discard) return false;
        if (skip.Checked) SetEnabled(false, owner);
        return true;
    }
}
