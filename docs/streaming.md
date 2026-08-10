# Streaming with overlay windows

An **overlay window** is a borderless, always-on-top window that draws one thing — the bingo board,
the scores, the team names or the match timer — so your streaming software can capture each of them
on its own. Open the manager with **Overlays...** on the toolbar: tick an overlay to open it, untick
to close it, and use **New overlay** for another. Everything on the right applies as you type it, and
is saved with your settings. Tick **Reopen overlays on startup**, under the list, if you want your
layout back the next time you launch.

The classic **Pop-Out Board** is unchanged and still works exactly as it did. If you are happy with
it, you can ignore all of this.

Two of the OBS settings below are **requirements, not preferences**. Neither failure looks like a
setting — one gives you a black rectangle, the other gives you the wrong window with no warning.

## Setting up an overlay in OBS

1. Open the overlay in Elden Bingo first, then add a **Window Capture** source in OBS and pick it
   from the **Window** list. Overlays are listed as
   `[EldenBingo.exe]: Elden Bingo - <your overlay name>`; the manager shows you the exact string
   under **OBS window title**.

2. Set **Capture Method** to **Windows 10 (1903 and up)**.

   **Required.** The default is *Automatic*, which picks *BitBlt (Windows 7 and up)* on most
   machines, and BitBlt cannot read an overlay window at all. What you get is a **solid black
   rectangle** — one single color over the whole frame, with nothing left in it for any filter to
   bring back. It is not a dark preview or a transparency problem; there is no picture there.

3. Set **Window Match Priority** to **Window title must match**.

   **Required.** OBS registers no default for this setting, so a source you never touch behaves as
   *Match title, otherwise find window of same type* — and every window this application owns, from
   the timer overlay to the main window, shares one window class and one executable name. Under that
   mode, whenever the overlay you picked is not open, the source **silently captures a different one
   of the app's windows**: another overlay, or, with all of them closed, the main Elden Bingo window
   with your lobby and console log in it, full frame. It then **keeps that window even after the
   right overlay comes back**, so you have to fix the source by hand while the wrong thing is on
   stream. Under *Window title must match* the source simply goes blank while the overlay is closed,
   and picks it up again by itself when it reopens.

## Renaming an overlay

The name in the manager is the window title OBS matches on, so renaming an overlay breaks any OBS
source set up under the old name.

It does **not** break a running stream. OBS resolves a title to a window once and holds on to that
window, so a rename mid-match changes nothing on screen. The break happens **the next time that
overlay opens** — or at the next restart of the app. Fix it by opening the OBS source's properties
and picking the overlay from the **Window** list again, or by renaming the overlay back.

## Lining up a names window with a scores window

Give both windows the **same Y** and the **same Height** in the manager's *Position and size* group,
and show the same number of teams. The rows then land on identical positions.

**Width does not matter.** The text size is worked out from the window's height alone, so you can
make the names column as narrow or as wide as your layout needs without the two drifting apart. Type
the numbers into the manager rather than dragging for them — dragging gets you close, and close is
what you will see on stream.

Two settings change that rule. A names window with **Rotate 90°** ticked runs its teams across the
window instead of down it, and takes its text size from the **Width**; match widths for that layout,
not heights. And **Pin font size** replaces the fitting altogether, so two windows still agree only
if you pin both to the same number.

To keep every team in the same place for a whole match, with no reflow when someone joins or leaves,
tick the teams you want under **Teams to show, and reserve room for:** in the *Panel* group. A
reserved row is held whether or not that team has joined. Tick none and the rows follow the live
roster instead.

## Transparency notes

- On the capture method above, an overlay window needs **no filter of any kind**. Its transparency is
  real, and OBS receives it directly — what shows through the window is whatever is behind it in your
  scene.
- The classic pop-out board is the one case where a filter still comes up. It has always keyed its
  background color out rather than being transparent, so on BitBlt it captures as an opaque brown
  box. Add a **Color Key** filter on `#241F1C` to remove it. Its default **Similarity** of 80 works;
  the usable range is roughly 20 to 80, because the board's own background is close to the key
  color and a higher setting starts taking the board with it.
- Do **not** use the **Chroma Key** filter for this. It defaults to a Similarity of 400, which eats
  the board along with the background.
