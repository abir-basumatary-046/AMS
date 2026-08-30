import React from "react";
import { useEmployees } from "../hooks/useEmployees";
import { useAssets } from "../hooks/useAssets";
import { useAssignments } from "../hooks/useAssignments";

function Card({ title, value }: { title: string; value: string | number }) {
  return (
    <div className="card">
      <div className="card-title">{title}</div>
      <div className="card-value">{value}</div>
    </div>
  );
}

export default function Dashboard() {
  const { data: employees } = useEmployees();
  const { data: assets } = useAssets();
  const { data: assignments } = useAssignments();

  const totalEmployees = employees?.length ?? 0;
  const totalAssets = assets?.length ?? 0;
  const assignedAssets =
    assets?.filter((a: any) => a.status === "Assigned").length ?? 0;
  const availableAssets =
    assets?.filter((a: any) => a.status === "Available").length ?? 0;

  // Top 5 employees by active assignments
  const activeAssignments =
    assignments?.filter((a: any) => !a.returnedDate) ?? [];
  const topMap: Record<string, number> = {};
  activeAssignments.forEach((a: any) => {
    topMap[a.employeeName] = (topMap[a.employeeName] || 0) + 1;
  });
  const top = Object.entries(topMap)
    .sort(([, a], [, b]) => b - a)
    .slice(0, 5);

  return (
    <section className="section">
      <div className="container">
        <h2 className="title is-4">Dashboard</h2>

        <div className="columns is-multiline">
          <div className="column is-3">
            <div className="box has-text-centered">
              <p className="heading">Total Employees</p>
              <p className="title">{totalEmployees}</p>
            </div>
          </div>
          <div className="column is-3">
            <div className="box has-text-centered">
              <p className="heading">Total Assets</p>
              <p className="title">{totalAssets}</p>
            </div>
          </div>
          <div className="column is-3">
            <div className="box has-text-centered">
              <p className="heading">Assigned Assets</p>
              <p className="title">{assignedAssets}</p>
            </div>
          </div>
          <div className="column is-3">
            <div className="box has-text-centered">
              <p className="heading">Available Assets</p>
              <p className="title">{availableAssets}</p>
            </div>
          </div>
        </div>

        <div className="box">
          <h3 className="title is-6">Top 5 Employees by Active Assignments</h3>
          <ol>
            {top.map(([name, count]) => (
              <li key={name}>
                {name} — {count}
              </li>
            ))}
          </ol>
        </div>
      </div>
    </section>
  );
}
