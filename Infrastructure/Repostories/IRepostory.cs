using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace warehousApp.Infrastructure.Repostories
{
    //تقرأ البيانات
    public interface IRepostory<T>
    {
        List<T> GetAll();   
        void SaveAll(List<T> items);
    }
}
