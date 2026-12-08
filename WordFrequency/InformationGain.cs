namespace WordFrequency
{
    public record LabeledDocument(string[] Classes, bool IsTraining,
        IReadOnlyDictionary<string, int> Frequencies);

    public record FeatureScore(string Word, double Gain);

    public static class InformationGain
    {
        public static double CalculateEntropy(IEnumerable<int> classCounts)
        {
            int[] counts = classCounts.ToArray();
            if (counts.Any(count => count < 0))
                throw new ArgumentException("Class counts cannot be negative.");
            double total = counts.Sum(count => (double)count);
            if (total == 0) return 0;

            double entropy = 0;
            foreach (int count in counts.Where(count => count > 0))
            {
                double probability = count / total;
                entropy -= probability * Math.Log2(probability);
            }
            return entropy;
        }

        public static FeatureScore[] Calculate(IReadOnlyList<LabeledDocument> documents,
            IReadOnlyList<string> vocabulary)
        {
            if (documents.Count == 0)
                throw new ArgumentException("Este necesar cel putin un document.");

            if (documents.Any(document => document.Classes.Length == 0))
                throw new InvalidDataException("Fiecare document trebuie sa aiba cel putin o clasa.");
            double initialEntropy = CalculateClassEntropy(documents);
            var scores = new List<FeatureScore>();
            foreach (string word in vocabulary)
            {
                // Pentru IG conteaza doar prezenta, nu numarul de aparitii.
                // Un cuvant absent din vectorul rar are frecventa 0.
                LabeledDocument[] present = documents.Where(document =>
                    document.Frequencies.GetValueOrDefault(word) > 0).ToArray();
                LabeledDocument[] absent = documents.Where(document =>
                    document.Frequencies.GetValueOrDefault(word) <= 0).ToArray();

                double presentWeight = (double)present.Length / documents.Count;
                double absentWeight = (double)absent.Length / documents.Count;
                double gain = initialEntropy
                    - presentWeight * CalculateClassEntropy(present)
                    - absentWeight * CalculateClassEntropy(absent);
                scores.Add(new FeatureScore(word, Math.Max(0, gain)));
            }
            return scores.ToArray();
        }

        private static double CalculateClassEntropy(IEnumerable<LabeledDocument> documents)
        {
            var classCounts = new Dictionary<string, int>(StringComparer.Ordinal);
            foreach (LabeledDocument document in documents)
            {
                // O clasa se numara o singura data in acelasi document.
                foreach (string label in document.Classes.Distinct(StringComparer.Ordinal))
                    classCounts[label] = classCounts.GetValueOrDefault(label) + 1;
            }
            return CalculateEntropy(classCounts.Values);
        }

        public static FeatureScore[] SelectByMinimumGain(IEnumerable<FeatureScore> scores, double minimumGain)
        {
            if (!double.IsFinite(minimumGain) || minimumGain < 0)
                throw new ArgumentOutOfRangeException(nameof(minimumGain));
            return scores.Where(score => score.Gain >= minimumGain)
                .OrderBy(score => score.Word, StringComparer.Ordinal).ToArray();
        }

    }
}
