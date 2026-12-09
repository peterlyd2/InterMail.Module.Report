using Microsoft.JSInterop;
using System.Threading.Tasks;

namespace InterMail.Module.WismoReport
{
    public class Interop
    {
        private readonly IJSRuntime _jsRuntime;

        public Interop(IJSRuntime jsRuntime)
        {
            _jsRuntime = jsRuntime;
        }
    }
}
