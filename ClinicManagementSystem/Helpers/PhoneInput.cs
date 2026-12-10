using System.Windows.Forms;

namespace ClinicManagementSystem.Helpers
{
    // Mobile number box: digits only, 11 digits max, shown as 0912-360-9802.
    public static class PhoneInput
    {
        private static bool busy = false;

        // Call once for each mobile number TextBox.
        public static void Attach(TextBox box)
        {
            box.MaxLength = 13; // 11 digits + 2 dashes

            box.KeyPress += (s, e) =>
            {
                // Allow digits and control keys (Backspace, Ctrl+C, Ctrl+V ...) only.
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                    e.Handled = true;
            };

            box.TextChanged += (s, e) =>
            {
                if (busy) return;

                string formatted = Format(box.Text);
                if (formatted == box.Text) return;

                busy = true;
                box.Text = formatted;
                box.SelectionStart = box.Text.Length;
                busy = false;
            };
        }

        // Puts a saved value into the box as it is, without reformatting it.
        // (An old record with a different style then still shows what is really stored.)
        public static void SetText(TextBox box, string? value)
        {
            busy = true;
            box.Text = value ?? "";
            busy = false;
        }

        // "09123609802" -> "0912-360-9802". Keeps only digits, at most 11.
        public static string Format(string? text)
        {
            string digits = Digits(text);
            if (digits.Length > 11) digits = digits.Substring(0, 11);

            if (digits.Length <= 4) return digits;
            if (digits.Length <= 7) return digits.Substring(0, 4) + "-" + digits.Substring(4);
            return digits.Substring(0, 4) + "-" + digits.Substring(4, 3) + "-" + digits.Substring(7);
        }

        // Empty is allowed (mobile number is optional). Otherwise it must be exactly 11 digits.
        public static bool IsValid(string? text)
        {
            string trimmed = (text ?? "").Trim();
            return trimmed == "" || Digits(trimmed).Length == 11;
        }

        private static string Digits(string? text)
        {
            var sb = new System.Text.StringBuilder();
            foreach (char c in text ?? "")
                if (c >= '0' && c <= '9') sb.Append(c);
            return sb.ToString();
        }
    }
}
