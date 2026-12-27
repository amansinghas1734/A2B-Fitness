/* PostgreSQL migration for A2B.
   Run against Database=A2B before starting the updated application.
*/

ALTER TABLE exercises
    ADD COLUMN IF NOT EXISTS uid integer NULL,
    ADD COLUMN IF NOT EXISTS muscle_group character varying(50) NULL;

ALTER TABLE todays_workout
    ADD COLUMN IF NOT EXISTS day_type character varying(40) NULL;

ALTER TABLE meals
    ADD COLUMN IF NOT EXISTS tdate date NULL;

CREATE TABLE IF NOT EXISTS workout_entries (
    wid bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    uid integer NOT NULL,
    t_date date NOT NULL,
    eid integer NOT NULL,
    sets integer NOT NULL,
    reps integer NOT NULL,
    weight numeric(7,2) NULL,
    calories_burned bigint NULL,
    CONSTRAINT workout_entries_uid_fkey
        FOREIGN KEY (uid) REFERENCES users(uid) ON DELETE CASCADE
);

CREATE INDEX IF NOT EXISTS "IX_WorkoutEntries_User_Date"
    ON workout_entries (uid, t_date);

/* ─── How calories are worked out ─────────────────────────────────────────
   Exercises.Reps           = reference reps for ONE set
   Exercises.CaloriesBurned = kcal burned by ONE set of that many reps
   kcal for a logged line   = CaloriesBurned x sets x (reps / Reps)
   The server recalculates this on save, so the stored figure can't be tampered with.
   ──────────────────────────────────────────────────────────────────────── */
