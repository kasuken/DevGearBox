using System;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using DevGearbox.Services;

namespace DevGearbox.Components;

public partial class HashGeneratorView : UserControl
{
    public HashGeneratorView()
    {
        InitializeComponent();
    }

    private void HashInput_TextChanged(object sender, TextChangedEventArgs e)
    {
        UpdateHashes();
    }

    private void UppercaseCheck_Changed(object sender, RoutedEventArgs e)
    {
        UpdateHashes();
    }

    // All four hashes are cheap for typed/pasted text, so they are recomputed live.
    private void UpdateHashes()
    {
        // TextChanged can fire during InitializeComponent before later elements exist.
        if (HashInput == null || Md5Output == null || Sha1Output == null || Sha256Output == null || Sha512Output == null || InputInfo == null)
            return;

        var input = HashInput.Text ?? string.Empty;
        InputInfo.Text = $"UTF-8 · {Encoding.UTF8.GetByteCount(input):N0} bytes";

        SetHash(Md5Output, input, Utils.HashGenerator.GenerateMD5);
        SetHash(Sha1Output, input, Utils.HashGenerator.GenerateSHA1);
        SetHash(Sha256Output, input, Utils.HashGenerator.GenerateSHA256);
        SetHash(Sha512Output, input, Utils.HashGenerator.GenerateSHA512);
    }

    private void SetHash(TextBox target, string input, Func<string, string> generator)
    {
        var upper = UppercaseCheck?.IsChecked == true;
        ToolActionHelper.SetOutput(target, () =>
        {
            var hash = generator(input);
            return upper ? hash.ToUpperInvariant() : hash;
        });
    }

    private void CopyHash_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: string algorithm })
            return;

        var (box, name) = algorithm switch
        {
            "MD5" => (Md5Output, "MD5 hash"),
            "SHA1" => (Sha1Output, "SHA-1 hash"),
            "SHA256" => (Sha256Output, "SHA-256 hash"),
            "SHA512" => (Sha512Output, "SHA-512 hash"),
            _ => (Sha256Output, "Hash")
        };

        Notifier.CopyToClipboard(box.Text, name);
    }

    private void Paste_Click(object sender, RoutedEventArgs e)
    {
        ToolActionHelper.Run(() =>
        {
            if (Clipboard.ContainsText())
            {
                HashInput.Text = Clipboard.GetText();
            }
            else
            {
                Notifier.Info("The clipboard doesn't contain text.");
            }
        });
    }

    private void Clear_Click(object sender, RoutedEventArgs e)
    {
        HashInput.Text = string.Empty;
        HashInput.Focus();
    }
}
