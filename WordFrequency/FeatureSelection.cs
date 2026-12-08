using System.Globalization;

namespace WordFrequency
{
    public static class FeatureSelection
    {
        // Etapa 1: calculam IG si copiem @data fara modificari.
        public static void CalculateGain(string inputFile, string outputFile)
        {
            var dataset = DatasetFile.Read(inputFile);
            FeatureScore[] scores = InformationGain.Calculate(dataset.Documents,
                dataset.Features.Select(feature => feature.Word).ToArray());
            // Copiem liniile originale: frecventele, clasele si marcajele nu se rescriu.
            string[] dataLines = File.ReadAllLines(inputFile)
                .SkipWhile(line => line.Trim() != "@data").ToArray();
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(outputFile))!);
            using var writer = new StreamWriter(outputFile);
            foreach (FeatureScore score in scores)
                writer.WriteLine($"@attribute {score.Word} {score.Gain.ToString("G17", CultureInfo.InvariantCulture)}");
            foreach (string line in dataLines) writer.WriteLine(line);
        }

        // Etapa 2: citim scorurile, pastram atributele si refacem vectorii.
        public static void SelectFeatures(string scoredFile, string outputFolder, double minimumGain)
        {
            var dataset = DatasetFile.Read(scoredFile);
            FeatureScore[] selected = InformationGain.SelectByMinimumGain(dataset.Features, minimumGain);
            DatasetFile.Write(Path.Combine(outputFolder, "training.txt"), selected,
                dataset.Documents.Where(document => document.IsTraining), false);
            DatasetFile.Write(Path.Combine(outputFolder, "testing.txt"), selected,
                dataset.Documents.Where(document => !document.IsTraining), false);
        }
    }
}
