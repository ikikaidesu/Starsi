using steamParser.parseService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace steamParser
{
    public class vm_navigation : mainViewModel
    {
        private string _text;
        public string text
        {
            get { return _text; }
            set
            {
                _text = value;
                OnPropertyChanged(nameof(text));
            }
        }

        public vm_navigation()
        {
            var parseService = new steamParseService();
            parseService.getParseData();
            text = "123";
        }
    }
}
