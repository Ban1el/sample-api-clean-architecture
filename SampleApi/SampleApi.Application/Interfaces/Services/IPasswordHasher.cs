using System;
using System.Collections.Generic;
using System.Text;

namespace SampleApi.Application.Interfaces.Services
{
    public interface IPasswordHasher
    {
        string HashPassword(string plainTextPassword);
        bool VerifyPassword(string plainTextPassword, string passwordHash);
    }
}
