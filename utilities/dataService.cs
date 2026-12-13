using steamParser.utilities.fileService;
using steamParser.utilities.dirService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using steamParser.utilities.dbService;

namespace steamParser.utilities
{
    public static class dataService
    {
        public static dirService.dirService dirService;
        public static fileService.fileService fileService;
        public static dbService.dbService dbService;
        public static string steamApiKeyFilePath;
        public static string steamgridApiKeyFilePath;
        public static string dbPath;
    }
}
