using Guna.UI2.WinForms;
using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace MiniTienda.Utilities
{
    static internal class TextBoxVerify
    {
        static public void Letras(KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        static public void Alfanumerico(KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        static public void Int(KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        static public void Float(KeyPressEventArgs e, string text, string selectedText = "")
        {
            if (char.IsControl(e.KeyChar))
                return;

            bool isDecimalSep = e.KeyChar == ',' || e.KeyChar == '.';
            string remainingText = text;
            if (!string.IsNullOrEmpty(selectedText))
            {
                int idx = remainingText.IndexOf(selectedText, StringComparison.Ordinal);
                if (idx >= 0)
                    remainingText = remainingText.Remove(idx, selectedText.Length);
            }

            bool alreadyHasSep = remainingText.Contains(',') || remainingText.Contains('.');

            if (!char.IsDigit(e.KeyChar) && (!isDecimalSep || alreadyHasSep))
            {
                e.Handled = true;
            }
        }

        static public void Float(KeyPressEventArgs e, Guna2TextBox textBox)
        {
            Float(e, textBox.Text, textBox.SelectedText);
        }

        static public void Nombre(KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != ' ')
            {
                e.Handled = true;
            }
        }

        static public void Cedula(KeyPressEventArgs e, string text, int selectionStart = -1, int selectionLength = 0)
        {
            if (char.IsControl(e.KeyChar))
                return;

            int pos = selectionStart >= 0 ? selectionStart : text.Length;

            if (pos == 0)
            {
                e.KeyChar = char.ToUpperInvariant(e.KeyChar);
                bool validPrefix = e.KeyChar == 'V' || e.KeyChar == 'P' || e.KeyChar == 'E' || e.KeyChar == 'J' || e.KeyChar == 'G';
                if (!validPrefix)
                {
                    e.Handled = true;
                    return;
                }

                // Si ya existe una letra inicial y no está seleccionada para reemplazarse, bloquear duplicado de letra
                if (text.Length > 0 && selectionLength == 0 && char.IsLetter(text[0]))
                {
                    e.Handled = true;
                }
            }
            else
            {
                if (!char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            }
        }

        static public void Cedula(KeyPressEventArgs e, Guna2TextBox textBox)
        {
            Cedula(e, textBox.Text, textBox.SelectionStart, textBox.SelectionLength);
        }

        static public void Telefono(KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != '+' && e.KeyChar != '-' && e.KeyChar != ' ')
            {
                e.Handled = true;
            }
        }

        static public void LimitarLargo(int max, KeyPressEventArgs e, string text)
        {
            if (text.Length >= max && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        static public bool IsValidCedulaOrRif(string? value)
        {
            if (string.IsNullOrWhiteSpace(value)) return false;
            return Regex.IsMatch(value.Trim().ToUpperInvariant(), @"^[VPEJG][0-9]{5,12}$");
        }

        static public bool IsValidPhone(string? value)
        {
            if (string.IsNullOrWhiteSpace(value)) return false;
            string trimmed = value.Trim();
            if (!Regex.IsMatch(trimmed, @"^\+?[0-9\-\s]+$")) return false;
            int digitCount = trimmed.Count(char.IsDigit);
            return digitCount >= 7 && digitCount <= 15;
        }
    }
}
