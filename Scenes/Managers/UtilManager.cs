using Godot;
using System;
using System.Collections.Generic;

public partial class UtilManager : Node
{
    public enum Seeds
    {
        CORN,
        TOMATO,
        PUMPKIN
    }

    public enum Objects
    {
        WALLS,
        DOOR,
        CARPET,
        BED,
        PLANT,
        SHELF,
        TABLE
    }

    public enum Resources
    {
        APPLE,
        WOOD,
        FISH,
        CORN,
        TOMATO,
        PUMPKIN
    }

    public enum Tools
    {
        HOE,
        AXE,
        SWORD,
        WATER,
        FISH
    }

    public enum ControlScheme
    {
        P1,
        P2
    }
    
    public static int TILE_SIZE=64;

}
