using practice1.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace practice1.ViewModel
{
    class CustomerVM: ViewModelBase
    {
        private readonly PageModel _pageModel;

        public int CustomerID
        {
            get { return _pageModel.CustomerCount; }
            set { _pageModel.CustomerCount = value; OnPropertyChanged(); }
        }

        public CustomerVM()
        {
            _pageModel = new PageModel();
            CustomerID = 100528;
        }
    }
}
