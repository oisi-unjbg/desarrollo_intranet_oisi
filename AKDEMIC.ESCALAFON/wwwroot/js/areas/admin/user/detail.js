

var Form = function () {
    var formValidate = null;
    var userInfo = {
        load: function () {
            var id = $("#Id").val();
            $.ajax({
                url: (`/admin/usuarios/${id}/informacion`).proto().parseURL()
            }).done(function (data) {
                $("#LaborRegime").val(data.laborRegime);
                $("#LaborCondition").val(data.laborCondition);
                $("#LaborCategory").val(data.laborCategory);
                $("#Dedication").val(data.dedication);
                $("#AcademicDepartmentId").val(data.academicDepartment);
                $("#Dependencies").val(data.userDependecies);
                $("#SelectedRoles").val(data.userRoles);
                $("#State").val(data.state);
                if (data.isTeacher)
                {
                    $("#dedicationContainer").css("display", "block");
                    $("#teacherAcademicDepartmentContainer").css("display", "flex");
                }
                if (data.isAdministrative) {
                    $("#administrativeContainer").css("display", "block");
                }
            });
        }
    }


    return {
        init: function () {
            userInfo.load();
        }
    }
}();

$(function () {
    Form.init();
});
