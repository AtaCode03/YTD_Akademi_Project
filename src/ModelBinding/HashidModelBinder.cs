using Microsoft.AspNetCore.Mvc.ModelBinding;
using YTDAkademi.Services;

namespace YTDAkademi.ModelBinding
{
    public sealed class HashidModelBinder : IModelBinder
    {
        private readonly IHashidService _hashidService;

        public HashidModelBinder(IHashidService hashidService)
        {
            _hashidService = hashidService;
        }

        public Task BindModelAsync(ModelBindingContext bindingContext)
        {
            if (bindingContext.ModelType != typeof(int) && bindingContext.ModelType != typeof(int?))
            {
                bindingContext.ModelState.AddModelError(
                    bindingContext.ModelName,
                    "Hashid binding can only target int or nullable int parameters.");
                return Task.CompletedTask;
            }

            var valueProviderResult = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);
            var hashid = valueProviderResult.FirstValue;

            if (!_hashidService.TryDecode(hashid, out var id))
            {
                bindingContext.ModelState.AddModelError(
                    bindingContext.ModelName,
                    "Invalid route id.");
                return Task.CompletedTask;
            }

            bindingContext.Result = ModelBindingResult.Success(id);
            return Task.CompletedTask;
        }
    }
}
