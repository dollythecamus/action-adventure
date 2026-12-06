# Action Adventure post-mortem

Honestly, this project sucked. The [assignment](reference/ASSIGNMENT.md) was heavy, but I didn't think it was impossible when I started. I was already badly burned out from other projects, and with everything else going on in my life it was hard to get much done on this one. I narrowly avoided failing the class, which I'm glad about. I'm still disappointed in what I turned in.

## What I made and what I turned in

I wanted a first-person game about climbing through a machine-run tower, reading what could see you, and hacking the building instead of fighting your way through it. I spent time finding movement that felt right: free flight gave way to dash, and climbing got a proper way to get onto a ledge. I worked on the pursuer and the tower's look separately. I also went from a recipe-driven tower builder to a kit I could edit directly in the scene. Those were real pieces of work, but for too long they were separate pieces.

The final build was basically empty. [Security Pocket](archive/log/level-kit-phase4.md) has an exposed approach and a vent route, a sensor and a pursuer, and terminals that change the room. That's an encounter sketch. It doesn't have a proper core gameplay loop, and it isn't close to the game I set out to make. The scripted checks tell me the routes and interactions worked in the editor; they don't tell me the result was much of a game.

## What I'd do differently

I'd make one rough room playable from entrance to exit much earlier. Give the player a reason to pick one route over another, let them see the consequence of that choice, and play it before spending more time on the motor, the enemy, or the tools for building the next room. I'd also cut scope based on the time and energy I actually have, not what I think I could get done under better circumstances. The requirements were demanding, but I was the one making those plans, and they didn't fit what I could do at the time.

## Unity and what comes next

Maybe five percent of my annoyance was with Unity itself. There are things about how it works that I just don't like, and I had to use it for the class. That's a personal preference, not an explanation for how the project turned out. The bigger factors were my own decisions, burnout, and what was going on in my life.

I prefer Godot, but I'm interested in looking beyond it too, including writing my own engine or game codebase to change how I make games. That's something I want to explore separately. I don't intend to turn this Unity codebase into a reusable package or library. The project has been submitted, and I'm leaving it here.
