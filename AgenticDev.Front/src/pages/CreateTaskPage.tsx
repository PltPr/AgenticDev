
import { useState } from "react";
import { useNavigate } from "react-router-dom";
import tasksApi from "../api/tasksApi";

function CreateTaskPage() {
  const navigate = useNavigate();

  const [description, setDescription] = useState("");
  const [projectPath, setProjectPath] = useState("");
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [error, setError] = useState("");

  const handleSubmit = async (event: React.FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    setError("");

    if (!description.trim() || !projectPath.trim()) {
      setError("Fill in both fields.");
      return;
    }

    try {
      setIsSubmitting(true);

      const task = await tasksApi.create({
        description: description.trim(),
        projectPath: projectPath.trim(),
      });

      navigate(`/tasks/${task.id}`);
    } catch (error) {
      setError("Failed to create task.");
      console.error(error);
    } finally {
      setIsSubmitting(false);
    }
  };

  return (
    <div className="mx-auto max-w-2xl">
      <h1 className="mb-8 text-xl font-medium text-white">
        AgenticDev
      </h1>

      <form onSubmit={handleSubmit} className="space-y-5">
        <div>
          <label className="mb-2 block text-sm text-slate-300">
            Task description
          </label>
          <textarea
            rows={6}
            value={description}
            onChange={(e) => setDescription(e.target.value)}
            className="w-full rounded border border-white/15 bg-transparent p-3 text-sm text-white outline-none focus:border-white/40"
          />
        </div>

        <div>
          <label className="mb-2 block text-sm text-slate-300">
            Project path
          </label>
          <input
            type="text"
            value={projectPath}
            onChange={(e) => setProjectPath(e.target.value)}
            className="w-full rounded border border-white/15 bg-transparent p-3 text-sm text-white outline-none focus:border-white/40"
          />
        </div>

        {error && <p className="text-sm text-red-400">{error}</p>}

        <button
          type="submit"
          disabled={isSubmitting}
          className="rounded border border-white/20 px-4 py-2 text-sm text-white hover:bg-white/10 disabled:opacity-50"
        >
          {isSubmitting ? "Creating..." : "Create task"}
        </button>
      </form>
    </div>
  );
}

export default CreateTaskPage;
