using SupportTicketSystem.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupportTicketSystem.Infrastructure.Storage
{
    public class LocalFileStorage : IFileStorage
    {
        // Outside wwwroot, so uploaded files are never served directly.
        private const string Folder = "Uploads";

        public string Save(Stream content, string extension)
        {
            Directory.CreateDirectory(Folder);

            // A generated name, so the client's file name never becomes a path.
            var path = Path.Combine(Folder, $"{Guid.NewGuid():N}{extension}");

            using var file = File.Create(path);
            content.CopyTo(file);

            return path;
        }
    }
}
