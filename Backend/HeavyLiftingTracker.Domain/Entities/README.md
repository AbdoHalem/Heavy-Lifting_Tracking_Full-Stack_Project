# Database Architecture & Models Documentation

This document explains the database structure and the relationships between the entities in the Heavy Lifting Tracker application.

## Overview
The database is designed to handle users (trainees and coaches), a catalog of exercises, and a deeply tracked workout history. The core complexity lies in how a workout session is structured: a session contains multiple exercises, and each exercise contains multiple sets.

---

## Entities & Relationships

### 1. ApplicationUser[cite: 26]
Represents the users of the system. It extends the standard ASP.NET `IdentityUser`.
* **Key Properties:** `FullName`, `IsMale`, `BodyWeight`, `SubscriptionPlan`.[cite: 26]
* **Relationships:**
  * **1-to-Many (Self-Referencing):** A user can be a coach who has many trainees. (`CoachId` links a trainee to their coach).[cite: 26]
  * **1-to-Many with `WorkoutSession`:** A single user can have multiple workout sessions over time.[cite: 26]

### 2. Exercise
This is a static dictionary/catalog of all available exercises in the gym (e.g., Bench Press, Squat, Deadlift).
* **Key Properties:** `Name`, `MuscleGroup` (e.g., Chest, Legs), `EquipmentType` (e.g., Barbell, Dumbbell).
* **Relationships:**
  * **1-to-Many with `WorkoutExercise`:** An exercise definition can be used in thousands of different workout sessions by different users.

### 3. WorkoutSession[cite: 24]
Represents a single visit to the gym by a user.
* **Key Properties:** `StartTime`, `EndTime`, `Notes`, `TotalVolume` (calculated sum of all weight lifted).[cite: 24]
* **Relationships:**
  * **Many-to-1 with `ApplicationUser`:** Each session belongs to one specific user.[cite: 24]
  * **1-to-Many with `WorkoutExercise`:** A single session contains multiple exercises performed during that specific gym visit.[cite: 24]

### 4. WorkoutExercise (The Junction Table)[cite: 23]
*This is the most critical table for understanding the structure.* It acts as a bridge (Junction) resolving the Many-to-Many relationship between `WorkoutSession` and `Exercise`. It represents *the act of performing a specific exercise during a specific session*.
* **Key Properties:** `SortOrder` (keeps track of which exercise was done first, second, etc., during the session).[cite: 23]
* **Relationships:**
  * **Many-to-1 with `WorkoutSession`:** Belongs to a specific session.[cite: 23]
  * **Many-to-1 with `Exercise`:** Links to the global exercise catalog to get the name and muscle group.[cite: 23]
  * **1-to-Many with `WorkoutSet`:** A user performs multiple sets for this specific exercise during this session.[cite: 23]

### 5. WorkoutSet[cite: 25]
Represents a single set of lifting (e.g., lifting 100kg for 5 reps).
* **Key Properties:** `SetNumber`, `Weight`, `Reps`, `RPE` (Rate of Perceived Exertion), `IsPersonalRecord`.[cite: 25]
* **Relationships:**
  * **Many-to-1 with `WorkoutExercise`:** Every set belongs directly to the specific exercise instance inside a session. *(Note: Sets are NOT linked directly to the WorkoutSession, they are linked to the WorkoutExercise).*[cite: 25]

---

## Relationship Hierarchy Summary (The Data Flow)

To retrieve a user's full workout history, the database traverses this path:
**`ApplicationUser`** ➔ has many ➔ **`WorkoutSession`** ➔ has many ➔ **`WorkoutExercise`** ➔ has many ➔ **`WorkoutSet`**