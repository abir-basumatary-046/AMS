import React, { useState } from "react";
import { useAssets } from "../hooks/useAssets";
import { useEmployees } from "../hooks/useEmployees";
import RightDrawer from "../components/RightDrawer";
import Pagination from "../components/Pagination";

function AssetRow({ a, onAssign, onReturn, onDelete }: any) {
  return (
    <tr>
      <td>{a.assetId}</td>
      <td>{a.assetTag}</td>
      <td>{a.assetName}</td>
      <td>{a.assetType}</td>
      <td>{new Date(a.purchaseDate).toLocaleDateString()}</td>
      <td>{a.purchaseCost.toFixed(2)}</td>
      <td>{a.status}</td>
      <td>{a.condition}</td>
      <td>
        {a.status !== "Assigned" ? (
          <button
            className="button is-small is-link"
            onClick={() => onAssign(a.assetId)}
          >
            Assign
          </button>
        ) : (
          <button
            className="button is-small is-warning"
            onClick={() => onReturn(a.assetId)}
          >
            Return
          </button>
        )}{" "}
        <button
          className="button is-small is-danger"
          onClick={() => onDelete(a.assetId)}
          style={{ marginLeft: 8 }}
          disabled={a.status === "Assigned"}
        >
          Delete
        </button>
      </td>
    </tr>
  );
}

export default function AssetsPage() {
  const { data, loading, error, create, remove, assign, ret } = useAssets();
  const { data: employees } = useEmployees();

  const [form, setForm] = useState({
    assetTag: "",
    assetName: "",
    assetType: "",
    purchaseDate: "",
    purchaseCost: 0,
    condition: "Good",
  });
  const [formErrors, setFormErrors] = useState<any>(null);
  const [backendError, setBackendError] = useState<any>(null);
  const [page, setPage] = useState(1);
  const [pageSize, setPageSize] = useState(10);

  const [assigningTo, setAssigningTo] = useState<number | null>(null);
  const [assignAssetId, setAssignAssetId] = useState<number | null>(null);
  const [assignDrawerOpen, setAssignDrawerOpen] = useState(false);
  const [createDrawerOpen, setCreateDrawerOpen] = useState(false);

  const onCreate = async () => {
    // client-side validation
    const errs: any = {};
    if (!form.assetTag || form.assetTag.trim() === "")
      errs.assetTag = "Asset tag is required.";
    if (!form.assetName || form.assetName.trim() === "")
      errs.assetName = "Asset name is required.";
    if (!form.purchaseDate || form.purchaseDate.trim() === "")
      errs.purchaseDate = "Purchase date is required.";
    if (
      form.purchaseCost == null ||
      isNaN(form.purchaseCost) ||
      Number(form.purchaseCost) < 0
    )
      errs.purchaseCost = "Purchase cost must be >= 0.";
    if (Object.keys(errs).length) {
      setFormErrors(errs);
      return;
    }
    setFormErrors(null);
    setBackendError(null);
    try {
      await create({ ...form });
      setForm({
        assetTag: "",
        assetName: "",
        assetType: "",
        purchaseDate: "",
        purchaseCost: 0,
        condition: "Good",
      });
      setCreateDrawerOpen(false);
    } catch (e: any) {
      setBackendError(e);
    }
  };

  const startAssign = (assetId: number) => {
    setAssignAssetId(assetId);
    setAssigningTo(
      employees && employees[0]?.employeeId ? employees[0].employeeId : null,
    );
    setAssignDrawerOpen(true);
  };

  const submitAssign = async () => {
    if (!assignAssetId || !assigningTo) return;
    await assign(assignAssetId, { employeeId: assigningTo });
    setAssignAssetId(null);
    setAssigningTo(null);
    setAssignDrawerOpen(false);
  };

  const submitReturn = async (assetId: number) => {
    await ret(assetId, {});
  };

  return (
    <section className="section">
      <div className="container">
        <h2 className="title is-4">Assets</h2>
        <div className="box">
          <div className="field">
            <div className="control">
              <button
                className="button is-primary"
                onClick={() => {
                  setCreateDrawerOpen(true);
                  setFormErrors(null);
                  setBackendError(null);
                }}
              >
                New Asset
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
          open={createDrawerOpen}
          onClose={() => setCreateDrawerOpen(false)}
          title="Create Asset"
        >
          {backendError && (
            <div className="notification is-danger">
              {JSON.stringify(backendError)}
            </div>
          )}
          <div className="field">
            <label className="label">Asset Tag</label>
            <div className="control">
              <input
                className={`input ${formErrors?.assetTag ? "is-danger" : ""}`}
                placeholder="Tag"
                value={form.assetTag}
                onChange={(e) => setForm({ ...form, assetTag: e.target.value })}
              />
            </div>
            {formErrors?.assetTag && (
              <p className="help is-danger">{formErrors.assetTag}</p>
            )}
          </div>

          <div className="field">
            <label className="label">Name</label>
            <div className="control">
              <input
                className={`input ${formErrors?.assetName ? "is-danger" : ""}`}
                placeholder="Name"
                value={form.assetName}
                onChange={(e) =>
                  setForm({ ...form, assetName: e.target.value })
                }
              />
            </div>
            {formErrors?.assetName && (
              <p className="help is-danger">{formErrors.assetName}</p>
            )}
          </div>

          <div className="field">
            <label className="label">Type</label>
            <div className="control">
              <input
                className="input"
                placeholder="Type"
                value={form.assetType}
                onChange={(e) =>
                  setForm({ ...form, assetType: e.target.value })
                }
              />
            </div>
          </div>

          <div className="field">
            <label className="label">Purchase Date</label>
            <div className="control">
              <input
                className={`input ${formErrors?.purchaseDate ? "is-danger" : ""}`}
                placeholder="YYYY-MM-DD"
                value={form.purchaseDate}
                onChange={(e) =>
                  setForm({ ...form, purchaseDate: e.target.value })
                }
              />
            </div>
            {formErrors?.purchaseDate && (
              <p className="help is-danger">{formErrors.purchaseDate}</p>
            )}
          </div>

          <div className="field">
            <label className="label">Purchase Cost</label>
            <div className="control">
              <input
                className={`input ${formErrors?.purchaseCost ? "is-danger" : ""}`}
                placeholder="0.00"
                type="number"
                value={form.purchaseCost}
                onChange={(e) =>
                  setForm({ ...form, purchaseCost: Number(e.target.value) })
                }
              />
            </div>
            {formErrors?.purchaseCost && (
              <p className="help is-danger">{formErrors.purchaseCost}</p>
            )}
          </div>

          <div className="field">
            <label className="label">Condition</label>
            <div className="control">
              <input
                className="input"
                placeholder="Condition"
                value={form.condition}
                onChange={(e) =>
                  setForm({ ...form, condition: e.target.value })
                }
              />
            </div>
          </div>

          <div className="field is-grouped">
            <div className="control">
              <button className="button is-primary" onClick={onCreate}>
                Create
              </button>
            </div>
            <div className="control">
              <button
                className="button is-light"
                onClick={() => setCreateDrawerOpen(false)}
              >
                Cancel
              </button>
            </div>
          </div>
        </RightDrawer>

        <RightDrawer
          open={assignDrawerOpen}
          onClose={() => setAssignDrawerOpen(false)}
          title={
            assignAssetId ? `Assign Asset #${assignAssetId}` : "Assign Asset"
          }
        >
          <div className="field">
            <label className="label">Employee</label>
            <div className="control">
              <div className="select is-fullwidth">
                <select
                  value={assigningTo ?? ""}
                  onChange={(e) => setAssigningTo(Number(e.target.value))}
                >
                  <option value="">Select employee</option>
                  {employees?.map((emp: any) => (
                    <option key={emp.employeeId} value={emp.employeeId}>
                      {emp.name} ({emp.employeeCode})
                    </option>
                  ))}
                </select>
              </div>
            </div>
          </div>
          <div className="field">
            <label className="label">Notes (optional)</label>
            <div className="control">
              <textarea className="textarea" placeholder="Notes..." rows={4} />
            </div>
          </div>
          <div className="field is-grouped">
            <div className="control">
              <button className="button is-primary" onClick={submitAssign}>
                Assign
              </button>
            </div>
            <div className="control">
              <button
                className="button is-light"
                onClick={() => setAssignDrawerOpen(false)}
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
            <table className="table is-fullwidth is-hoverable">
              <thead>
                <tr>
                  <th>ID</th>
                  <th>Tag</th>
                  <th>Name</th>
                  <th>Type</th>
                  <th>Purchase</th>
                  <th>Cost</th>
                  <th>Status</th>
                  <th>Condition</th>
                  <th>Actions</th>
                </tr>
              </thead>
              <tbody>
                {data
                  ?.slice((page - 1) * pageSize, page * pageSize)
                  .map((a) => (
                    <AssetRow
                      key={a.assetId}
                      a={a}
                      onAssign={(id: number) => startAssign(id)}
                      onReturn={(id: number) => submitReturn(id)}
                      onDelete={(id: number) => remove(id)}
                    />
                  ))}
              </tbody>
            </table>
            <div style={{ marginTop: 8 }}>
              <Pagination
                total={data?.length || 0}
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
