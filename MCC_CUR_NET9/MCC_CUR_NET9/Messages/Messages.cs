using CommunityToolkit.Mvvm.Messaging.Messages;
using MCC_CUR_NET9.Models;

namespace MCC_CUR_NET9.Messages;

public sealed class CursilhoPadraoChangedMessage : ValueChangedMessage<Cursilho?>
{
    public CursilhoPadraoChangedMessage(Cursilho? cursilhoPadrao) : base(cursilhoPadrao) { }
}

public sealed class DatabaseChangedMessage : ValueChangedMessage<string>
{
    public DatabaseChangedMessage() : base("reload") { }
}
