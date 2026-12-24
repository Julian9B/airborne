namespace Airborne.Features.Crew
{
    using Airborne.Features.Shared;
    using System;
    using System.Collections.Generic;
    using UnityEngine;

    public class CrewManager : MonoBehaviour
    {
        public static CrewManager instance;

        [Header("Tasks")]
        public List<CrewTask> tasks = new();

        public int TotalCrew { get; private set; }
        public int UnassignedCrew { get; private set; }

        public Dictionary<string, CrewTask> taskLookup;

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
        }

        public void Init(int crewCapacity)
        {
            var newTaskLookup = new Dictionary<string, CrewTask>();
            foreach (var task in tasks)
            {
                if (task == null || string.IsNullOrWhiteSpace(task.taskId))
                {
                    throw new InvalidOperationException("Crew tasks must have a non-empty task ID.");
                }

                if (newTaskLookup.ContainsKey(task.taskId))
                {
                    throw new InvalidOperationException($"Duplicate crew task ID: '{task.taskId}'.");
                }

                newTaskLookup.Add(task.taskId, task);
            }

            TotalCrew = crewCapacity;
            UnassignedCrew = TotalCrew;
            taskLookup = newTaskLookup;
            foreach (var task in tasks)
            {
                task.assigned = 0;
            }
        }

        public bool AssignCrew(string taskId)
        {
            var task = GetTask(taskId);
            int crewAssignment = GameManager.instance.airship.crewAssignment;

            if (UnassignedCrew < crewAssignment)
            {
                return false;
            }

            task.assigned += crewAssignment;
            UnassignedCrew -= crewAssignment;
            return true;
        }

        public bool RemoveCrew(string taskId)
        {
            var task = GetTask(taskId);
            int crewAssignment = GameManager.instance.airship.crewAssignment;

            if (task.assigned < crewAssignment)
            {
                return false;
            }

            task.assigned -= crewAssignment;
            UnassignedCrew += crewAssignment;
            return true;
        }

        public float GetAssigned(string taskId)
        {
            return Mathf.InverseLerp(0, TotalCrew, GetTask(taskId).assigned);
        }

        private CrewTask GetTask(string taskId)
        {
            if (taskId == null)
            {
                throw new ArgumentNullException(nameof(taskId));
            }

            if (string.IsNullOrWhiteSpace(taskId))
            {
                throw new ArgumentException("Crew task ID must not be empty.", nameof(taskId));
            }

            if (taskLookup == null)
            {
                throw new InvalidOperationException("CrewManager must be initialized before accessing tasks.");
            }

            if (!taskLookup.TryGetValue(taskId, out var task))
            {
                throw new ArgumentException($"Unknown crew task ID: '{taskId}'.", nameof(taskId));
            }

            return task;
        }
    }
}
