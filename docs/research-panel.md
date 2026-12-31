# The research panel

The panel shows how far your research projects are. It only reads files; you or Claude Code write them. Without such files the panel stays hidden.

## Which projects it finds

A project appears when both are true:

1. **Claude Desktop** has a session (Code tab) in the folder of the project.
2. The folder has a roadmap: `configs\research\phases.yaml`.

The two projects with the newest sessions are shown.

## 1. The roadmap: `configs\research\phases.yaml`

The panel reads this file line by line, so keep the indentation and the quotes as they are here:

```yaml
phases:
  - id: 0
    name: Data
    tasks:
      - {id: "0.1", title: "Download the dataset"}
      - {id: "0.2", title: "Make the splits"}
  - id: 1
    name: Baselines
    tasks:
      - {id: "1.1", title: "Train the baseline"}
```

## 2. What is done: `logs\system\checklist_state.json`

Optional. A phase is over when it is approved. `"AS EXPECTED"` colors it green, any other outcome yellow.

```json
{
  "tasks": { "0.1": { "status": "DONE" }, "0.2": { "status": "DONE" } },
  "phases": { "0": { "pi_approval": { "approved": true }, "outcome": "AS EXPECTED" } }
}
```

## 3. The summary: `logs\system\widget_status.json`

Optional, but this is what fills the panel. Keep every text to about 60 characters.

```json
{
  "updated": "2026-12-29T11:00:00+07:00",
  "name": "Tiny Object Detection",
  "goal": "Beat the baseline by 2 mAP on an edge device",
  "phase": { "id": 1, "name": "baselines" },
  "results": [
    { "date": "2026-12-28", "text": "Baseline reaches 41.2 mAP", "ok": true, "source": "results/baseline.json" }
  ],
  "next": "1.2: measure the speed on the device",
  "next_prompt": "Run step 1.2 and report the speed.",
  "waiting": [ { "id": "D1", "text": "choose the device", "blocks": "1.2" } ],
  "tasks": [ { "id": "1.1", "text": "train the baseline", "note": "epoch 31/50" } ],
  "jobs": [ { "run": "train.py", "for": "train the baseline, run 2 of 3", "gives": "mAP and weights for step 1.2" } ],
  "deadline": "2027-03-01"
}
```

| Field | Where it shows |
|---|---|
| `results` | Newest first, at most three. `"ok": false` marks a negative result |
| `next`, `next_prompt` | The next step, and the text that the button "Chép lệnh" (copy the command) copies |
| `waiting` | Decisions that only you can take. `blocks` names what waits for them |
| `tasks` | Shorter texts and notes for the tasks of the current phase. A note with a fraction, such as `epoch 31/50`, draws a progress bar while code of the project runs |
| `jobs` | What a script is for and what comes out of it. `run` is a piece of its command: `train.py`, or `train.py --runs M02` to tell two apart |

### Code that runs

Nothing to set up. The line "Đang chạy" (running) shows how long a script of the project has been at work, and its name. The two oldest are on the panel; the details list all of them with their arguments. Below stand "Mục đích" (what it is for) and "Thu được" (what comes out of it), from `jobs`. Without an entry there, the purpose is the description that Claude Code gave the command when it started it in the background.

- A program counts if it is Python, R, Julia, MATLAB, Octave, or a download or conversion with curl, wget, aria2c, ffmpeg or rclone (of these only the name is shown), and its command, its own file (such as `.venv`) or its working folder lies in the folder of the project.
- A script that starts others, such as data loaders, counts once. Those younger than 30 seconds, and helpers such as Jupyter kernels or TensorBoard, are left out.
- The time counts from the start of the program. A training that was resumed begins again at zero.
- Projects with running code come first.

### While Claude works

While a Claude session works in the project, the panel shows its current step. After a session that wrote no new summary, it shows the closing line of that session.

### Let Claude Code write it

Add this to the `CLAUDE.md` of your project:

> **Widget status.** Before you end any turn that changed a result, the next step or an open decision, rewrite `logs/system/widget_status.json`. Fields: `updated` (local ISO time), `name`, `goal`, `phase` (`id`, `name`), `results` (newest first, at most three: `date`, `text`, `ok`, `source`), `next`, `next_prompt`, `waiting` (`id`, `text`, `blocks`), `tasks` (`id`, `text`, `note`; `epoch 31/50` for one that runs), `jobs` (`run`, `for`, `gives`: written before a script is started, kept while it runs), `deadline` (YYYY-MM-DD). Each text is one line of at most 60 characters. Every number comes from the file named in `source`; negative results are listed too. When the study is closed, add `closed` with the date (YYYY-MM-DD) and keep `goal` and `results`.

## Finished studies

The three newest are listed under "Đã hoàn thành" (finished). With more than three, the button "Xem tất cả" (see all) opens the whole list. A study gets there in one of two ways:

- its `widget_status.json` has `"closed": "2026-12-29"`; or
- it stands in `finished-studies.json` in the folder of the theme. Use this for studies without the files above. The file is yours and stays out of Git:

```json
[
  {
    "name": "Speech Emotion Study",
    "closed": "2026-11-19",
    "goal": "Conference paper",
    "path": "D:\\Research\\Speech",
    "results": [ { "text": "Reached 81 % on the test set", "ok": true } ]
  }
]
```

Only `name` is required.
