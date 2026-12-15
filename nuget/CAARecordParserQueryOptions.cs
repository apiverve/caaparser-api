using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.CAARecordParser
{
    /// <summary>
    /// Query options for the CAA Record Parser API
    /// </summary>
    public class CAARecordParserQueryOptions
    {
        /// <summary>
        /// The CAA record string to parse. A full record set, such as dig output with one record per line, is accepted, as are zone-file lines whose owner is @ or left out (CAA 0 issue ...); the top-level fields describe the first record and records/policy cover all of them
        /// </summary>
        [JsonProperty("record")]
        public string Record { get; set; }
    }
}
