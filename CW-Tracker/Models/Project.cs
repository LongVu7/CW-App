using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace CW_Tracker.Models
{
    public class Project
    {
        [JsonPropertyName("id")]
        public String Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("projectCode")]
        public string ProjectCode { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; }

        [JsonPropertyName("manager")]
        public string Manager { get; set; }

        [JsonPropertyName("budget")]
        public double Budget { get; set; }

        [JsonPropertyName("description")]
        public string Description { get; set; }

        [JsonPropertyName("startDate")]
        public string StartDate { get; set; }

        [JsonPropertyName("endDate")]
        public string EndDate { get; set; }

        [JsonPropertyName("clientInfo")]
        public string ClientInfo { get; set; }

        [JsonPropertyName("specialRequirement")]
        public string SpecialRequirement { get; set; }

        [JsonPropertyName("additionalInfo")]
        public string AdditionalInfo { get; set; }

        [JsonPropertyName("valid")]
        public bool Valid { get; set; }

        public Project()
        {
            Id = Guid.NewGuid().ToString();
        }
    }
}
