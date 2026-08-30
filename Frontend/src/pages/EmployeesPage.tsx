import React, { useState } from "react";
import { useEmployees } from "../hooks/useEmployees";
import { useAssignments } from "../hooks/useAssignments";
import RightDrawer from "../components/RightDrawer";
import Pagination from "../components/Pagination";

function EmployeeRow({
  e,
  onDelete,
  disableDelete,
}: {
  e: any;
  onDelete: (id: number) => void;
  disableDelete?: boolean;
}) {
  return (
    <tr>
      <td>{e.employeeId}</td>
      <td>{e.employeeCode}</td>
      <td>{e.name}</td>
      <td>{e.email}</td>
      <td>{e.department}</td>
      <td>{new Date(e.joiningDate).toLocaleDateString()}</td>
      <td>{e.isActive ? "Yes" : "No"}</td>
      <td>
        <button
          className="button is-small is-danger"
          onClick={() => onDelete(e.employeeId)}
          disabled={disableDelete}
        >
          Delete
        </button>
      </td>
    </tr>
  );
}

export default function EmployeesPage() {
  const { data: listData, loading, error, create, remove } = useEmployees();
  const { data: assignments } = useAssignments();
  const assignedEmployeeIds = new Set<number>(
    (assignments || []).filter((a) => !a.returnedDate).map((a) => a.employeeId),
  );
  const [code, setCode] = useState("");
  const [name, setName] = useState("");
  const [email, setEmail] = useState("");
  const [department, setDepartment] = useState("");
  const [drawerOpen, setDrawerOpen] = useState(false);
  const [formErrors, setFormErrors] = useState<any>(null);
  const [backendError, setBackendError] = useState<any>(null);
  const [page, setPage] = useState(1);
  const [pageSize, setPageSize] = useState(10);

  const onCreate = async () => {
    await create({ employeeCode: code, name, email });
    setCode("");
    setName("");
    setEmail("");
  };

  return (
    <section className="section">
      <div className="container">
        <h2 className="title is-4">Employees</h2>

        <div className="box">
          <div className="field">
            <div className="control">
              <button
                className="button is-primary"
                onClick={() => {
                  setDrawerOpen(true);
                  setFormErrors(null);
                  setBackendError(null);
                }}
              >
                New Employee
              </button>
            </div>
          </div>
          {error && (
            <div className="notification is-danger">
              {JSON.stringify(error)}
            </div>
          )}
        </div>

        <RightDrawer
          open={drawerOpen}
          onClose={() => setDrawerOpen(false)}
          title="Create Employee"
        >
          {backendError && (
            <div className="notification is-danger">
              {JSON.stringify(backendError)}
            </div>
          )}
          <div className="field">
            <label className="label">Employee Code</label>
            <div className="control">
              <input
                className={`input ${formErrors?.employeeCode ? "is-danger" : ""}`}
                placeholder="Code"
                value={code}
                onChange={(e) => setCode(e.target.value)}
              />
            </div>
            {formErrors?.employeeCode && (
              <p className="help is-danger">{formErrors.employeeCode}</p>
            )}
          </div>

          <div className="field">
            <label className="label">Name</label>
            <div className="control">
              <input
                className={`input ${formErrors?.name ? "is-danger" : ""}`}
                placeholder="Name"
                value={name}
                onChange={(e) => setName(e.target.value)}
              />
            </div>
            {formErrors?.name && (
              <p className="help is-danger">{formErrors.name}</p>
            )}
          </div>

          <div className="field">
            <label className="label">Email</label>
            <div className="control">
              <input
                className={`input ${formErrors?.email ? "is-danger" : ""}`}
                placeholder="Email"
                value={email}
                onChange={(e) => setEmail(e.target.value)}
              />
            </div>
            {formErrors?.email && (
              <p className="help is-danger">{formErrors.email}</p>
            )}
          </div>

          <div className="field">
            <label className="label">Department</label>
            <div className="control">
              <input
                className="input"
                placeholder="Department (optional)"
                value={department}
                onChange={(e) => setDepartment(e.target.value)}
              />
            </div>
          </div>

          <div className="field is-grouped">
            <div className="control">
              <button
                className="button is-primary"
                onClick={async () => {
                  // client-side validation
                  const errs: any = {};
                  if (!code || code.trim() === "")
                    errs.employeeCode = "Employee code is required.";
                  if (!name || name.trim() === "")
                    errs.name = "Name is required.";
                  const emailVal = (email || "").trim();
                  if (!emailVal) errs.email = "Email is required.";
                  else {
                    const re = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
                    if (!re.test(emailVal)) errs.email = "Email is not valid.";
                  }
                  if (Object.keys(errs).length) {
                    setFormErrors(errs);
                    return;
                  }
                  setFormErrors(null);
                  setBackendError(null);
                  try {
                    await create({
                      employeeCode: code.trim(),
                      name: name.trim(),
                      email: emailVal,
                      department: department || undefined,
                    });
                    setDrawerOpen(false);
                    setCode("");
                    setName("");
                    setEmail("");
                    setDepartment("");
                  } catch (e: any) {
                    setBackendError(e);
                  }
                }}
              >
                Create
              </button>
            </div>
            <div className="control">
              <button
                className="button is-light"
                onClick={() => setDrawerOpen(false)}
              >
                Cancel
              </button>
            </div>
          </div>
        </RightDrawer>

        {loading ? (
          <div>Loading...</div>
        ) : error ? (
          <div className="notification is-danger">{JSON.stringify(error)}</div>
        ) : (
          <div className="box">
            <table className="table is-fullwidth is-striped">
              <thead>
                <tr>
                  <th>ID</th>
                  <th>Code</th>
                  <th>Name</th>
                  <th>Email</th>
                  <th>Department</th>
                  <th>Joining</th>
                  <th>Active</th>
                  <th>Actions</th>
                </tr>
              </thead>
              <tbody>
                {listData
                  ?.slice((page - 1) * pageSize, page * pageSize)
                  .map((e) => (
                    <EmployeeRow
                      key={e.employeeId}
                      e={e}
                      onDelete={(id) => remove(id)}
                      disableDelete={assignedEmployeeIds.has(e.employeeId)}
                    />
                  ))}
              </tbody>
            </table>
            <div style={{ marginTop: 8 }}>
              <Pagination
                total={listData?.length || 0}
                page={page}
                pageSize={pageSize}
                onPageChange={(p) => setPage(p)}
                onPageSizeChange={(s) => {
                  setPageSize(s);
                  setPage(1);
                }}
              />
            </div>
          </div>
        )}
      </div>
    </section>
  );
}
