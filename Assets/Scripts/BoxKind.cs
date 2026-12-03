// What a box is. BoxWorld keeps one matrix list per kind so each kind can get its own color/material.
public enum BoxKind
{
    Player,
    Ground,
    Obstacle,   
    Hazard,         
    Enemy,
    PowerupFireball, 
    PowerupLife,     
    PowerupInvincible, 
    Goal,
    Fireball       
}