using Fapanese.Models.Entities;

namespace Fapanese.Services.Implementations
{
    internal static class QuestionGradingHelper
    {
        public static string GetCorrectAnswer(Question q)
        {
            var type = NormalizeType(q.QuestionType);
            var optionKey = GetCorrectOptionKey(q);
            if (optionKey != null) return optionKey;

            return type switch
            {
                "FILL" or "FILLIN" or "FILLINBLANK" => q.FillAnswer ?? q.CorrectAnswer ?? string.Empty,
                _ => q.CorrectAnswer ?? q.FillAnswer ?? string.Empty
            };
        }

        public static bool IsCorrect(Question q, string? userAnswer)
        {
            var expected = GetCorrectAnswer(q);
            if (string.IsNullOrWhiteSpace(expected) || string.IsNullOrWhiteSpace(userAnswer)) return false;

            var type = NormalizeType(q.QuestionType);
            var given = NormalizeAnswer(userAnswer);
            var optionKey = GetCorrectOptionKey(q);
            if (optionKey != null)
            {
                var correctOptionText = GetOptionText(q, optionKey);
                return given == optionKey.ToLowerInvariant()
                    || given == NormalizeAnswer(correctOptionText)
                    || given == NormalizeAnswer(q.CorrectAnswer);
            }

            foreach (var accepted in expected.Split(new[] { '|', ';' }, StringSplitOptions.RemoveEmptyEntries))
            {
                var normalizedExpected = NormalizeAnswer(accepted);
                if (type.Contains("TRUE") || normalizedExpected is "true" or "false")
                {
                    if (NormalizeBoolean(normalizedExpected) == NormalizeBoolean(given)) return true;
                }
                else if (normalizedExpected == given)
                {
                    return true;
                }
            }

            return false;
        }

        private static string? GetCorrectOptionKey(Question q)
        {
            var raw = NormalizeAnswer(q.CorrectAnswer);
            if (raw is "a" or "b" or "c" or "d") return raw.ToUpperInvariant();

            foreach (var key in new[] { "A", "B", "C", "D" })
            {
                if (!string.IsNullOrWhiteSpace(GetOptionText(q, key)) && NormalizeAnswer(GetOptionText(q, key)) == raw)
                    return key;
            }

            return null;
        }

        private static string? GetOptionText(Question q, string key)
        {
            return key switch
            {
                "A" => q.OptionA,
                "B" => q.OptionB,
                "C" => q.OptionC,
                "D" => q.OptionD,
                _ => null
            };
        }

        private static string NormalizeType(string? value)
        {
            return (value ?? string.Empty).Trim().ToUpperInvariant().Replace("_", string.Empty).Replace("-", string.Empty).Replace(" ", string.Empty);
        }

        private static string NormalizeAnswer(string? value)
        {
            var normalized = string.Join(" ", (value ?? string.Empty).Trim().Split(Array.Empty<char>(), StringSplitOptions.RemoveEmptyEntries));
            if (normalized.Length == 2 && normalized[1] == '.' && normalized[0] is >= 'A' and <= 'D') return normalized[0].ToString().ToLowerInvariant();
            return normalized.ToLowerInvariant();
        }

        private static string NormalizeBoolean(string value)
        {
            return value switch
            {
                "true" or "t" or "yes" or "y" or "1" or "dung" or "đúng" => "true",
                "false" or "f" or "no" or "n" or "0" or "sai" => "false",
                _ => value
            };
        }
    }
}
