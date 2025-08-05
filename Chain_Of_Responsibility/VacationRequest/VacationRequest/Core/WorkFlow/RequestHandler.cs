using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VacationRequest.Core.WorkFlow
{
    internal abstract class RequestHandler : IRequestHandler
    {
        private  IRequestHandler _next;

        // what inheretice from this class it must be implement abstarct method
        public abstract void Process(VcationRequest request);  
       

        public void SetNextHandler(IRequestHandler next)
        {
            _next = next;
        }

        protected void CallNext(VcationRequest request)
        {
            if(_next != null) 
                _next.Process(request);
        }
    }
}
