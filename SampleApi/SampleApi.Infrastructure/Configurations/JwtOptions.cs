using System;
using System.Collections.Generic;
using System.Text;

namespace SampleApi.Infrastructure.Configurations
{
    public class JwtOptions
    {
        public const string SectionName = "Jwt";
        public string Issuer { get; set; } = string.Empty;
        public string Audience { get; set; } = string.Empty;
        public string Key { get; set; } = string.Empty;
        public int AccessTokenMinutes { get; set; } = 15;
    }
}
