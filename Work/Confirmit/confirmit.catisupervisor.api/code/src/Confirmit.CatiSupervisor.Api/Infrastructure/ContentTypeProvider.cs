using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Infrastructure;

public class ContentTypeProvider
{
    private readonly IDictionary<string, string> _mappings = new Dictionary<string, string>(StringComparer.InvariantCultureIgnoreCase)
    {
        { ".aa", "audio/audible" },
        { ".AAC", "audio/aac" },
        { ".aax", "audio/vnd.audible.aax" },
        { ".ac3", "audio/ac3" },
        { ".ADT", "audio/vnd.dlna.adts" },
        { ".ADTS", "audio/aac" },
        { ".aif", "audio/x-aiff" },
        { ".aifc", "audio/aiff" },
        { ".aiff", "audio/aiff" },
        { ".ape", "audio/ape" },
        { ".au", "audio/basic" },
        { ".caf", "audio/x-caf" },
        { ".cdda", "audio/aiff" },
        { ".flac", "audio/flac" },
        { ".gsm", "audio/x-gsm" },
        { ".m3u", "audio/x-mpegurl" },
        { ".m3u8", "audio/x-mpegurl" },
        { ".m4a", "audio/m4a" },
        { ".m4b", "audio/m4b" },
        { ".m4p", "audio/m4p" },
        { ".m4r", "audio/x-m4r" },
        { ".mid", "audio/mid" },
        { ".midi", "audio/mid" },
        { ".mp3", "audio/mpeg" },
        { ".pls", "audio/scpls" },
        { ".ra", "audio/x-pn-realaudio" },
        { ".ram", "audio/x-pn-realaudio" },
        { ".rmi", "audio/mid" },
        { ".rpm", "audio/x-pn-realaudio-plugin" },
        { ".sd2", "audio/x-sd2" },
        { ".smd", "audio/x-smd" },
        { ".smx", "audio/x-smd" },
        { ".smz", "audio/x-smd" },
        { ".snd", "audio/basic" },
        { ".wav", "audio/wav" },
        { ".wave", "audio/wav" },
        { ".wax", "audio/x-ms-wax" },
        { ".wma", "audio/x-ms-wma" }
    };

    public string GetMimeType(string extension)
    {
        extension ??= string.Empty;

        if (!extension.StartsWith("."))
        {
            extension = "." + extension;
        }

        return _mappings.TryGetValue(extension, out var mime) ? mime : "application/octet-stream";
    }
}