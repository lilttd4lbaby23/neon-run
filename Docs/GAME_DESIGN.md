# Neon Run — initial game brief

## High concept

Neon Run is a controller-first, third-person street-racing game set in a
fictional coastal city. Players build a reputation through legal, closed-course
street events, tune and personalize cars, and unlock new neighborhoods and
vehicles. The presentation aims for grounded materials, lighting, and vehicle
weight, while keeping the handling forgiving and readable on a television.

The game uses original names, locations, vehicles, art, writing, and music.
Its inspiration is the broad arcade street-racing genre, not any one game's
protected content.

## Player experience

- Readable racing at TV distance: large typography, strong contrast, clear
  checkpoint colors, and no small touch-only controls.
- Gamepad-first input, with keyboard support in the editor and a usable remote
  navigation path for menus.
- Responsive arcade handling with speed-sensitive steering, controllable
  slides, braking, and a limited boost resource.
- Events emphasize clean routes, close finishes, and learning the city rather
  than police chases or online competition.

## Setting and progression

The working setting is **Vesper Bay**, a fictional port city with a bright
waterfront, a dense downtown, warehouse roads, and hillside connectors. The
first release should prioritize one polished, compact district over a large
empty map.

Progression is planned around a small event ladder. Finishing events earns
credits and reputation; credits unlock cars and visual/handling upgrades.
Handling upgrades should offer choices rather than a single mandatory build.
The first playable milestone uses a temporary square-loop course and a single
placeholder car.

## Scope and milestones

1. **Foundation:** Unity project conventions, a controller-friendly driving
   prototype, a checkpoint race, and an Android TV build checklist.
2. **Vertical slice:** one authored neighborhood, one finished car, a race
   flow, pause/settings menus, and persistent local progress.
3. **Content:** more event types, cars, upgrades, and a second district, using
   original or appropriately licensed assets.
4. **Release readiness:** performance and compatibility passes on real Android
   TV devices, accessibility, save migration, QA, and store requirements.

The repository currently implements only the foundation milestone. A
production-quality game and realistic final art require authored assets,
iteration, and testing on target hardware; the primitive prototype is not a
substitute for those steps.

## Android TV constraints

- Landscape presentation; gamepad is the primary driving device.
- Menu focus must be visible and operable with a D-pad, gamepad, and supported
  TV remotes; gameplay must not depend on touch.
- Use URP and scalable settings, test both quality and performance modes, and
  avoid assuming a specific GPU, controller mapping, or Android TV model.
- Target performance and minimum device requirements will be set after
  profiling on representative hardware. Editor simulation is not device
  certification.
