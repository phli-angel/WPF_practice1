using practice1.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace practice1.ViewModel
{
    class SettingVM: ViewModelBase
    {
        private readonly PageModel _pageModel;

        public bool Settings
        {
            get
            {
                return _pageModel.LocationStatus;
            }
            set
            {
                _pageModel.LocationStatus = value; OnPropertyChanged();
            }
        }

        public SettingVM()
        {
            _pageModel = new PageModel();
            Settings = true;
        }
    }
}
