import { NavLink } from "react-router-dom";

function Sidebar() {
  return (
    <aside className="w-48 shrink-0 border-r border-white/10 p-5">
      <h1 className="mb-8 text-sm font-medium text-white">AgenticDev</h1>

      <nav className="flex flex-col gap-3 text-sm">
        <NavLink
          to="/"
          end
          className={({ isActive }) =>
            isActive ? "text-white" : "text-slate-500"
          }
        >
          Dashboard
        </NavLink>

        <NavLink
          to="/tasks/new"
          className={({ isActive }) =>
            isActive ? "text-white" : "text-slate-500"
          }
        >
          Create task
        </NavLink>

        <NavLink
          to="/projects"
          className={({ isActive }) =>
            isActive ? "text-white" : "text-slate-500"
          }
        >
          Projects
        </NavLink>
      </nav>
    </aside>
  );
}

export default Sidebar;
