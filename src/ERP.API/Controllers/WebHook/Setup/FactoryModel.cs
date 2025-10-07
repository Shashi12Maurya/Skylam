using System.Collections.Generic;

namespace ERP.API
{
    public class FactoryModel
    {
        public string Name { get; set; }
        public string DB { get; set; }
        public string BaseUrl { get; set; }
        public Dictionary<string, string> Endpoints { get; set; } // Key-value pairs for endpoints

    }
}

