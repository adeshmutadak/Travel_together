using CommonLayer.EncryptAndDecrypt;
using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Travel_Together.Entity.Request;
using Travel_Together.Models;

namespace Services
{
    public class AuthService :IAuthService
    {
        private readonly IAuthRepo authRepo;
        private readonly ICryptoHelper _crypto;

        public AuthService(IAuthRepo authRepo, ICryptoHelper crypto)
        {
            _crypto=crypto;
            this.authRepo = authRepo;
        }

        public User Register(RegistedRequest req)
        {
            if (authRepo.GetByEmail(req.email!) != null)
                throw new Exception("Email already exists");

            string pwd = _crypto.Encrypt(req.password!);

            var user = new User
            {
                full_name = req.full_name,
                email = req.email,
                password_hash = pwd,
                photo_url = req.photoBase64
            };

            authRepo.Add(user);
            return user;
        }

        

    }
}
