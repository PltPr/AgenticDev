import { Outlet } from "react-router-dom";
import Header from "./Header";
import Sidebar from "./Sidebar";

function MainLayout() {
  return (
    <div className="flex min-h-screen bg-[#0b0f14] text-slate-200">
      <Sidebar />

      <div className="min-w-0 flex-1">
        <Header />
        <main className="mx-auto max-w-4xl px-6 py-8">
          <Outlet />
        </main>
      </div>
    </div>
  );
}

export default MainLayout;
