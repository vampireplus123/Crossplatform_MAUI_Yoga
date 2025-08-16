using System.Collections.Generic;

namespace MauiApp1.Services
{
    public class FirestoreResponse
    {
        public List<Document> Documents { get; set; }
    }

    public class Document
    {
        public string Name { get; set; }
        public Dictionary<string, FirestoreValue> Fields { get; set; }
    }
}