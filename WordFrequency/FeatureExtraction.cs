namespace WordFrequency
{
    public static class FeatureExtraction
    {
        // Rezultatul extragerii: un dictionar comun si vectorii cu marcaje train/test.
        public static void CreateDataset(string trainingFolder, string testingFolder, string outputFile)
        {
            var documents = new List<LabeledDocument>();
            documents.AddRange(LoadDocuments(trainingFolder, true));
            documents.AddRange(LoadDocuments(testingFolder, false));

            // Construim dictionarul din cuvintele deja numarate, fara sa recitim articolele.
            FeatureScore[] features = documents.SelectMany(document => document.Frequencies.Keys)
                .Distinct(StringComparer.Ordinal)
                .Order(StringComparer.Ordinal)
                .Select(word => new FeatureScore(word, 0)).ToArray();

            DatasetFile.Write(outputFile, features, documents, true);
        }

        private static IEnumerable<LabeledDocument> LoadDocuments(string folder, bool isTraining)
        {
            foreach (string file in Directory.GetFiles(folder, "*.txt").Order(StringComparer.Ordinal))
            {
                string[] topics = VectorMetadata.ReadTopics(file);
                if (topics.Length == 0)
                    throw new InvalidDataException($"Lipsesc clasele documentului: {file}");

                yield return new LabeledDocument(topics, isTraining, LocalVectors.CreateLocalVector(file));
            }
        }
    }
}
