using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace YTDAkademi.ModelBinding
{
    [AttributeUsage(AttributeTargets.Parameter)]
    public sealed class FromHashidAttribute : ModelBinderAttribute
    {
        public FromHashidAttribute()
            : base(typeof(HashidModelBinder))
        {
            BindingSource = BindingSource.Path;
        }

        public FromHashidAttribute(string routeValueName)
            : this()
        {
            Name = routeValueName;
        }
    }
}
