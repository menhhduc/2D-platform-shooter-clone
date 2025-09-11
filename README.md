# 2D Hero Shooter Platform

# Acknowledgement
This project was created by **Nguyen Le Minh Duc**\
Special thanks to the SuperNZT team for supervise me in the making of this project.

# About
- **Unity Version**: 6000.0.40f1
- **IDE**: JetBrains Rider 2025.1.4

# Description
*2d Hero Shooter Platform* is a mobile side-scrolling platformer designed with stage-based progression and combat-oriented gameplay. Players control a character who must navigate through increasingly challenging environments featuring obstacles, vertical and horizontal movement elements, and strategically placed enemies. To advance to subsequent stages, players are required to eliminate all hostile entities encountered, integrating precise movement mechanics with combat interactions. The game leverages physics-based character control, modular level design, and reusable enemy prefabs to create a scalable and optimized gameplay experience suitable for mobile devices.

# Methods
**1. DOTween**
- **Purpose**: Create smooth and dynamic enemy movement behaviors that can be easily adjusted for difficulty scaling.
- **Implementation**:
  - Enemy movement paths are defined using DOTween sequences, enabling precise control of position, rotation, and timing without the need for manual interpolation.
  - Movement patterns include horizontal patrols, vertical oscillations, and scripted attack motions, all parameterized for stage-specific difficulty adjustments.
 
**2. RaycastHit2D Detection**
- **Purpose**: Enable responsive targeting, collision detection, and interaction logic for both player and enemies.
- **Implementation**:
  - The player character uses `RaycastHit2D` to identify and lock into enemies
  - Enemies also employ `RaycastHit2D` to detect environmental obstacles, track the player, and trigger attacks when in range.

**3. Performance Considerations**
- DOTween provides high-performance tweening, reducing Update-based computations for animations.
- RaycastHit2D is optimized using layer masks, distance thresholds, and caching to minimize unnecessary physics checks.
- Object Pooling is applied for all projectiles, enemies, and effects.
