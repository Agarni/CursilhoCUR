using CommunityToolkit.Mvvm.Messaging.Messages;
using CursilhoCUR.Models;

namespace CursilhoCUR.Messages;

public sealed class CursilhoPadraoChangedMessage : ValueChangedMessage<Cursilho?>
{
    public CursilhoPadraoChangedMessage(Cursilho? cursilhoPadrao) : base(cursilhoPadrao) { }
}

public sealed class DatabaseChangedMessage : ValueChangedMessage<string>
{
    public DatabaseChangedMessage() : base("reload") { }
}
