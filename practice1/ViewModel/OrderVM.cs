using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using practice1.Model;

namespace practice1.ViewModel
{
    class OrderVM: ViewModelBase
    {
        private readonly PageModel _pageModel;

        public DateTime DisplayOrderDate
        {
            get { return _pageModel.OrderDate; }
            set { _pageModel.OrderDate = value; OnPropertyChanged(); }
        }

        public OrderVM()
        {
            _pageModel = new PageModel();
            DisplayOrderDate = DateTime.Now;
        }
    }
}
