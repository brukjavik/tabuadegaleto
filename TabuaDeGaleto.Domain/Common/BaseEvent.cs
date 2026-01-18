/*
 * This reference to MediatR it's a small, intentional compromise that simplifies
 * domain event handling. The Domain layer references MediatR's INotification marker
 * interface, but doesn't depend on any of its behavior - just the contract.
 * 
 * The actual impact is minimal: one package reference and a single use of 
 * INotification in BaseEvent. If needed, this can easily be reversed later with
 * very little effort.
 */

using MediatR;

namespace TabuaDeGaleto.Domain.Common
{
    public abstract class BaseEvent : INotification
    {
    }
}
