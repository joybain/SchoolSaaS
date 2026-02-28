//$(document).ready(function () {

//    const apiBaseUrl = "/api/ClassInfo";
//    console.log(apiBaseUrl);
//    loadClasses();

//    function loadClasses() {
//        $.ajax({
//            url: apiBaseUrl,
//            method: "GET",
//            success: function (data) {
//                renderTable(data);
//            },
//            error: function (xhr) {
//                console.log(xhr.responseText);
//                alert("ডাটা লোড করা যায়নি!");
//            }
//        });
//    }

//    function renderTable(items) {
//        const $tbody = $("#classTbody");
//        $tbody.empty();

//        if (!items || items.length === 0) {
//            $tbody.append(`
//                <tr>
//                    <td colspan="4" class="text-center text-muted">No data found</td>
//                </tr>
//            `);
//            return;
//        }

//        items.forEach(function (item, index) {
//            const id = item.id ?? item.Id;
//            const className = item.className ?? item.ClassName ?? "";
//            const classId = item.classId ?? item.ClassId ?? "";

//            $tbody.append(`
//                <tr>
//                    <td>${index + 1}</td>
//                    <td>${escapeHtml(className)}</td>
//                    <td>${classId}</td>
//                    <td>
//                        <button class="btn btn-sm btn-warning me-1 btn-edit"
//                                data-id="${id}"
//                                data-name="${escapeAttr(className)}"
//                                data-classid="${classId}">
//                            Edit
//                        </button>

//                        <button class="btn btn-sm btn-danger btn-delete"
//                                data-id="${id}">
//                            Delete
//                        </button>
//                    </td>
//                </tr>
//            `);
//        });
//    }

//    // CREATE
//    $("#createClassForm").on("submit", function (e) {
//        e.preventDefault();

//        const payload = {
//            ClassName: $("#className").val().trim(),
//            ClassId: Number($("#classId").val())
//        };

//        $.ajax({
//            url: apiBaseUrl,
//            method: "POST",
//            contentType: "application/json",
//            data: JSON.stringify(payload),
//            success: function () {
//                bootstrap.Modal.getInstance(document.getElementById("createClassModal")).hide();
//                $("#createClassForm")[0].reset();
//                loadClasses();
//            },
//            error: function (xhr) {
//                console.log(xhr.responseText);
//                alert("Create failed!");
//            }
//        });
//    });

//    // OPEN EDIT MODAL
//    $(document).on("click", ".btn-edit", function () {
//        $("#editId").val($(this).data("id"));
//        $("#editClassName").val($(this).data("name"));
//        $("#editClassId").val($(this).data("classid"));

//        new bootstrap.Modal(document.getElementById("editClassModal")).show();
//    });

//    // UPDATE
//    $("#editClassForm").on("submit", function (e) {
//        e.preventDefault();

//        const id = $("#editId").val();

//        const payload = {
//            Id: Number(id), // optional, but okay
//            ClassName: $("#editClassName").val().trim(),
//            ClassId: Number($("#editClassId").val())
//        };

//        $.ajax({
//            url: `${apiBaseUrl}/${id}`,
//            method: "PUT",
//            contentType: "application/json",
//            data: JSON.stringify(payload),
//            success: function () {
//                bootstrap.Modal.getInstance(document.getElementById("editClassModal")).hide();
//                loadClasses();
//            },
//            error: function (xhr) {
//                console.log(xhr.responseText);
//                alert("Update failed!");
//            }
//        });
//    });

//    // DELETE
//    $(document).on("click", ".btn-delete", function () {
//        const id = $(this).data("id");
//        if (!confirm("আপনি কি নিশ্চিত ডিলিট করবেন?")) return;

//        $.ajax({
//            url: `${apiBaseUrl}/${id}`,
//            method: "DELETE",
//            success: function () {
//                loadClasses();
//            },
//            error: function (xhr) {
//                console.log(xhr.responseText);
//                alert("Delete failed!");
//            }
//        });
//    });

//    // Helpers
//    function escapeHtml(text) {
//        return String(text)
//            .replaceAll("&", "&amp;")
//            .replaceAll("<", "&lt;")
//            .replaceAll(">", "&gt;")
//            .replaceAll('"', "&quot;")
//            .replaceAll("'", "&#039;");
//    }

//    function escapeAttr(text) {
//        return String(text).replaceAll('"', "&quot;");
//    }
//});
$(document).ready(function () {

    const apiBaseUrl = "/api/ClassInfo";
    console.log("✅ script loaded");
    console.log("➡️ Calling:", apiBaseUrl);

    $.ajax({
        url: apiBaseUrl,
        method: "GET",
        success: function (data) {
            console.log("✅ SUCCESS DATA:", data);
        },
        error: function (xhr) {
            console.log("❌ STATUS:", xhr.status);
            console.log("❌ CONTENT-TYPE:", xhr.getResponseHeader("content-type"));
            console.log("❌ RESPONSE:", xhr.responseText);

            alert("Load failed: " + xhr.status);
        }
    });

});

