// Origine.ResourceSystem/Core/Interfaces/IResourceLoader
using System;

// Origine.ResourceSystem/Core/Exceptions/ResourceExceptions.cs
namespace Origine.ResourceSystem.Exceptions
{
    public class ResourceException : Exception
    {
        public ResourceException(string message) : base(message) { }
        public ResourceException(string message, Exception inner) : base(message, inner) { }
    }

    public class ResourceLoadException : ResourceException
    {
        public string Address { get; }
        public ResourceLoadException(string address, string message)
            : base($"Failed to load resource at '{address}': {message}")
        {
            Address = address;
        }
    }

    public class ResourceDownloadException : ResourceException
    {
        public string Url { get; }
        public ResourceDownloadException(string url, string message)
            : base($"Failed to download resource from '{url}': {message}")
        {
            Url = url;
        }
    }

    public class ResourceVersionException : ResourceException
    {
        public string Version { get; }
        public ResourceVersionException(string version, string message)
            : base($"Version error for '{version}': {message}")
        {
            Version = version;
        }
    }
}
