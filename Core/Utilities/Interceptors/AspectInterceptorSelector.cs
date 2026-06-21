using Castle.DynamicProxy;
using Core.Aspects.Autofac.Performance;
using System.Reflection;

namespace Core.Utilities.Interceptors
{
    public class AspectInterceptorSelector : IInterceptorSelector
    {
        public IInterceptor[] SelectInterceptors(Type type, MethodInfo method, IInterceptor[] interceptors)
        {
            var classAttributes = type.GetCustomAttributes<MethodInterceptionBaseAttribute>
                (true).ToList();
            var methodAttributes = type.GetMethod(method.Name)
                .GetCustomAttributes<MethodInterceptionBaseAttribute>(true);
            classAttributes.AddRange(methodAttributes);
            classAttributes.Add(new PerformanceAspect(5));
            // Tüm metodların loglamasını yapabiliriz buradan
            // https://github.com/engindemirog/NetCoreBackend/blob/master/Core/Aspects/Autofac/Logging/LogAspect.cs
            // linkinden logging kısımlarını inceleyebiliriz, ekleyebiliriz. Burada loglama için FileLogger kullanabiliriz.
            //classAttributes.Add(new ExceptionLogAspect(typeof(FileLogger)));

            return classAttributes.OrderBy(x => x.Priority).ToArray();
        }
    }
}
