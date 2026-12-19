namespace Jam.Cassettes2D
{
    /// <summary>Baskı oyununun oyuncuya gösterdiği kısa uyarılar (B-06); yazıları PressTextsSO'dan gelir.</summary>
    public enum PressNotice
    {
        None,
        PickBoth,
        PickInk,
        PickStencil,
        SheetFull,
        Ready,
        WrongColor,
        WrongStencil,
        WrongLayer,
        Cleared,
        Empty,
        FirstLayer,
        TimeUp,
        Memory,
    }

    /// <summary>Sanat atölyesinin akışı: aşama kartı → kağıt gelir → baskı → kağıt gider → ... → final (kaset biter).</summary>
    public enum PressPhase
    {
        Intro,
        Inbound,
        Play,
        Outbound,
        Finale,
    }
}
