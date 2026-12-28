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

The repository now implements a playable vertical-slice prototype: one
generated course, an AI rival, three one-to-three-lap events, event unlocks,
credit rewards, local best times, car paint and three upgrade tracks. The scene
uses procedural low-poly vehicle/city construction, generated tile textures,
and synthesized audio loops/effects with immediate-mode UI. These are original
prototype assets, not realistic final art or a finished sound mix.
Production-quality content, broader event variety, and testing on target
hardware remain future work; the prototype is not a substitute for those steps.

## Prototype rules

- Finish an event to record its best time, earn its credit reward, and count
  toward unlocking later events. Beat the event target to earn a 50% bonus.
- The event board contains one, two, and three-lap versions of the loop. Each
  uses a rival with a higher target pace; the AI is a waypoint-following
  placeholder, not a production racing opponent.
- The garage saves paint and engine, handling, and boost upgrades locally with
  Unity PlayerPrefs. Upgrade levels are capped at three.
- Upgrade prices begin at 250 credits and rise by 250 credits per level.
- Race progress requires checkpoints in order on every lap. A completed run
  can be restarted, and pausing preserves the current race state.
- These rules and times are prototype tuning values, not final balance.

## Android TV constraints

- Landscape presentation; gamepad is the primary driving device.
- Menu focus must be visible and operable with a D-pad, gamepad, and supported
  TV remotes; gameplay must not depend on touch.
- Use URP and scalable settings, test both quality and performance modes, and
  avoid assuming a specific GPU, controller mapping, or Android TV model.
- Target performance and minimum device requirements will be set after
  profiling on representative hardware. Editor simulation is not device
  certification.
