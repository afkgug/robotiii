using UnityEngine;

public static class GameData
{
    public enum BodyType { None, Body1, Body2, Body3 } // Добавили Body3
    public enum WeaponType { None, VerticalBlade, HorizontalBlade, Bucket, Hammer, Stick, Ram } // Добавили Stick и Ram

    public static BodyType SelectedBody { get; set; } = BodyType.None;
    public static WeaponType SelectedWeapon { get; set; } = WeaponType.None;

    public static void Reset()
    {
        SelectedBody = BodyType.None;
        SelectedWeapon = WeaponType.None;
    }
}