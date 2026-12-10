import { useEffect, useState } from "react";
import { Link, useParams } from "react-router-dom";
import tasksApi from "../api/tasksApi";
import { AiTaskStatus } from "../models/AiTasks";
import type { AiTask } from "../models/AiTasks";

const statusNames: Record<AiTaskStatus, string> = {
  [AiTaskStatus.Pending]: "Pending",
  [AiTaskStatus.Planning]: "Planning",
  [AiTaskStatus.AwaitingApproval]: "Awaiting approval",
  [AiTaskStatus.Rejected]: "Rejected",
  [AiTaskStatus.Developing]: "Developing",
  [AiTaskStatus.Reviewing]: "Reviewing",
  [AiTaskStatus.Completed]: "Completed",
  [AiTaskStatus.Failed]: "Failed",
};

function TaskDetailsPage() {
  const { id } = useParams<{ id: string }>();

  const [task, setTask] = useState<AiTask | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const [processing, setProcessing] = useState(false);

  const fetchTask = async () => {
    if (!id) return;

    try {
      const data = await tasksApi.getById(id);
      setTask(data);
    } catch (error) {
      setError("Failed to load task.");
      console.error(error);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchTask();
  }, [id]);

  const handleDecision = async (approve: boolean) => {
    if (!id) return;

    try {
      setProcessing(true);
      setError("");

      if (approve) {
        await tasksApi.approvePlan(id);
      } else {
        await tasksApi.rejectPlan(id);
      }

      await fetchTask();
    } catch (error) {
      setError("Failed to update task.");
      console.error(error);
    } finally {
      setProcessing(false);
    }
  };

  if (loading) return <p>Loading...</p>;
  if (!task) return <p>{error || "Task not found."}</p>;

  return (
    <div className="space-y-6">
      <Link to="/projects">Back to projects</Link>

      <h1 className="text-xl">Task details</h1>

      {error && <p>{error}</p>}

      <section>
        <h2>Description</h2>
        <p>{task.description}</p>
      </section>

      <section>
        <h2>Project path</h2>
        <p>{task.projectPath}</p>
      </section>

      <section>
        <h2>Status</h2>
        <p>{statusNames[task.status]}</p>
      </section>

      <section>
        <h2>Created at</h2>
        <p>{new Date(task.createdAt).toLocaleString()}</p>
      </section>

      {task.plan && (
        <section>
          <h2>Plan</h2>
          <pre className="whitespace-pre-wrap">{task.plan}</pre>
        </section>
      )}

      {task.plannedCompletedAt && (
        <section>
          <h2>Planning completed</h2>
          <p>{new Date(task.plannedCompletedAt).toLocaleString()}</p>
        </section>
      )}

      {task.status === AiTaskStatus.AwaitingApproval && (
        <section className="flex gap-4">
          <button disabled={processing} onClick={() => handleDecision(true)}>
            Accept plan
          </button>

          <button disabled={processing} onClick={() => handleDecision(false)}>
            Reject plan
          </button>
        </section>
      )}

      {task.developerSummary && (
        <section>
          <h2>Developer summary</h2>
          <p>{task.developerSummary}</p>
        </section>
      )}

      {task.developerChanges && (
        <section>
          <h2>Developer changes</h2>
          <pre className="whitespace-pre-wrap">{task.developerChanges}</pre>
        </section>
      )}

      {task.developerCompletedAt && (
        <section>
          <h2>Development completed</h2>
          <p>{new Date(task.developerCompletedAt).toLocaleString()}</p>
        </section>
      )}

      {task.reviewApproved !== undefined && (
        <section>
          <h2>Review approved</h2>
          <p>{task.reviewApproved ? "Yes" : "No"}</p>
        </section>
      )}

      {task.isBuildSuccess !== undefined && (
        <section>
          <h2>Build successful</h2>
          <p>{task.isBuildSuccess ? "Yes" : "No"}</p>
        </section>
      )}

      {task.reviewSummary && (
        <section>
          <h2>Review summary</h2>
          <p>{task.reviewSummary}</p>
        </section>
      )}

      {task.reviewIssues && (
        <section>
          <h2>Review issues</h2>
          <pre className="whitespace-pre-wrap">{task.reviewIssues}</pre>
        </section>
      )}

      {task.reviewedAt && (
        <section>
          <h2>Reviewed at</h2>
          <p>{new Date(task.reviewedAt).toLocaleString()}</p>
        </section>
      )}
    </div>
  );
}

export default TaskDetailsPage;
