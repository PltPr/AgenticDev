import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import tasksApi from "../api/tasksApi";
import type { Project } from "../models/AiTasks";

const statuses = [
  "Pending",
  "Planning",
  "AwaitingApproval",
  "Rejected",
  "Developing",
  "Reviewing",
  "Completed",
  "Failed",
];

function ProjectsPage() {
  const [projects, setProjects] = useState<Project[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");

  useEffect(() => {
    const fetchProjects = async () => {
      try {
        const data = await tasksApi.getProjects();
        setProjects(data);
      } catch (error) {
        setError("Failed to load projects.");
        console.error(error);
      } finally {
        setLoading(false);
      }
    };

    fetchProjects();
  }, []);

  if (loading) return <p>Loading...</p>;
  if (error) return <p>{error}</p>;

  return (
    <div>
      <h1 className="mb-6 text-xl text-white">Projects</h1>

      {projects.length === 0 && <p>No projects found.</p>}

      <div className="space-y-8">
        {projects.map((project) => (
          <section key={project.projectPath}>
            <h2 className="mb-3 text-sm font-medium text-white">
              {project.projectPath}
            </h2>

            <div className="space-y-2">
              {project.tasks.map((task) => (
                <Link
                  key={task.id}
                  to={`/tasks/${task.id}`}
                  className="flex justify-between gap-4 border-b border-white/10 py-3 text-sm hover:bg-white/5"
                >
                  <span>{task.description}</span>
                  <span className="shrink-0 text-slate-400">
                    {statuses[task.status] ?? task.status}
                  </span>
                </Link>
              ))}
            </div>
          </section>
        ))}
      </div>
    </div>
  );
}

export default ProjectsPage;
