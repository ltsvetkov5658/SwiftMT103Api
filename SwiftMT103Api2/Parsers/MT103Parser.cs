using SwiftMT103Api2.Models;

namespace SwiftMT103Api2.Parsers
{
    public class MT103Parser
    {
        public MT103Message Parse(string rawMessage)
        {
            var message = new MT103Message
            {
                RawMessage = rawMessage
            };

            // Извличаме блоковете
            message.Block1 = ExtractBlock(rawMessage, "1");
            message.Block2 = ExtractBlock(rawMessage, "2");
            message.Block3 = ExtractBlock(rawMessage, "3");
            message.Block5 = ExtractBlock(rawMessage, "5");

            // Извличаме блок 4 и парсваме полетата
            var block4 = ExtractBlock4(rawMessage);
            if (!string.IsNullOrEmpty(block4))
            {
                ParseBlock4(block4, message);
            }

            return message;
        }

        private string? ExtractBlock(string raw, string blockNumber)
        {
            var start = raw.IndexOf($"{{{blockNumber}:");
            if (start == -1) return null;

            var contentStart = raw.IndexOf(':', start) + 1;
            var depth = 1;
            var i = contentStart;

            while (i < raw.Length && depth > 0)
            {
                if (raw[i] == '{') depth++;
                else if (raw[i] == '}') depth--;
                if (depth > 0) i++;
            }

            return raw.Substring(contentStart, i - contentStart);
        }

        private string? ExtractBlock4(string raw)
        {
            var start = raw.IndexOf("{4:");
            if (start == -1) return null;

            var contentStart = start + 3;
            var end = raw.IndexOf("\r\n-}", contentStart);
            if (end == -1) end = raw.IndexOf("\n-}", contentStart);
            if (end == -1) return null;

            return raw.Substring(contentStart, end - contentStart).Trim();
        }

        private void ParseBlock4(string block4, MT103Message message)
        {
            // Разделяме блок 4 на отделни полета
            // Всяко поле започва с :XX: или :XXX: на нов ред
            var fields = SplitIntoFields(block4);

            foreach (var field in fields)
            {
                var colonEnd = field.IndexOf(':', 1);
                if (colonEnd == -1) continue;

                var tag = field.Substring(1, colonEnd - 1);
                var value = field.Substring(colonEnd + 1).Trim();

                switch (tag)
                {
                    case "20":
                        message.Field20 = value;
                        break;
                    case "23B":
                        message.Field23B = value;
                        break;
                    case "32A":
                        ParseField32A(value, message);
                        break;
                    case "50K":
                    case "50A":
                    case "50F":
                        ParseField50(value, message);
                        break;
                    case "59":
                    case "59A":
                        ParseField59(value, message);
                        break;
                    case "70":
                        message.Field70 = value;
                        break;
                    case "71A":
                        message.Field71A = value;
                        break;
                }
            }
        }

        private List<string> SplitIntoFields(string block4)
        {
            var fields = new List<string>();
            var lines = block4.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);

            string? currentField = null;

            foreach (var line in lines)
            {
                // Нов таг започва с :XX: или :XXX:
                if (line.StartsWith(":") && line.Length > 2 && line.IndexOf(':', 1) > 1)
                {
                    if (currentField != null)
                        fields.Add(currentField);
                    currentField = line;
                }
                else if (currentField != null)
                {
                    // Продължение на предишното поле (многоредово)
                    currentField += "\n" + line;
                }
            }

            if (currentField != null)
                fields.Add(currentField);

            return fields;
        }

        private void ParseField32A(string value, MT103Message message)
        {
            // Формат: YYMMDDCCCAAAA,AA
            // Пример: 240115EUR1500,00
            if (value.Length < 9) return;

            var datePart = value.Substring(0, 6);
            var currencyPart = value.Substring(6, 3);
            var amountPart = value.Substring(9).Replace(",", ".");

            if (DateTime.TryParseExact(datePart, "yyMMdd",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out var date))
            {
                message.Field32ADate = date;
            }

            message.Field32ACurrency = currencyPart;

            if (decimal.TryParse(amountPart,
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out var amount))
            {
                message.Field32AAmount = amount;
            }
        }

        private void ParseField50(string value, MT103Message message)
        {
            // Първият ред е IBAN (започва с /)
            // Следващите редове са име и адрес
            var lines = value.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
            if (lines.Length == 0) return;

            var firstLine = lines[0].Trim();
            if (firstLine.StartsWith("/"))
                message.Field50AccountNumber = firstLine.Substring(1);
            else
                message.Field50Name = firstLine;

            var nameAndAddress = new List<string>();
            for (int i = 1; i < lines.Length; i++)
                nameAndAddress.Add(lines[i].Trim());

            if (nameAndAddress.Count > 0)
                message.Field50Name = nameAndAddress[0];
            if (nameAndAddress.Count > 1)
                message.Field50Address = string.Join(", ", nameAndAddress.Skip(1));
        }

        private void ParseField59(string value, MT103Message message)
        {
            // Същата структура като Field50
            var lines = value.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
            if (lines.Length == 0) return;

            var firstLine = lines[0].Trim();
            if (firstLine.StartsWith("/"))
                message.Field59AccountNumber = firstLine.Substring(1);
            else
                message.Field59Name = firstLine;

            var nameAndAddress = new List<string>();
            for (int i = 1; i < lines.Length; i++)
                nameAndAddress.Add(lines[i].Trim());

            if (nameAndAddress.Count > 0)
                message.Field59Name = nameAndAddress[0];
            if (nameAndAddress.Count > 1)
                message.Field59Address = string.Join(", ", nameAndAddress.Skip(1));
        }
    }
}