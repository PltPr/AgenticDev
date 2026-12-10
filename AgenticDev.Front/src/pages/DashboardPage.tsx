import { Link } from "react-router-dom";

function DashboardPage() {
  return (
    <div>
      <h1 className="mb-6 text-xl font-medium text-white">AgenticDev</h1>

      <Link to="/tasks/new" className="text-sm text-white underline">
        Create task
      </Link>
    </div>
  );
}

export default DashboardPage;
