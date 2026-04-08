var arrayFiles = [];
"use strict";

//var connectionString = 'http://sigau-chat.azurewebsites.net/appHub?username=' + userId;
var connectionString = 'https://localhost:44302/appHub?username=' + userId;

var connection = new signalR.HubConnectionBuilder().withUrl(connectionString).build();
//var connection = new signalR.HubConnectionBuilder().withUrl("http://sigau-chat.azurewebsites.net/appHub").build();
var connectionId;
connection
    .start()
    .then(function () {
        connection.invoke('getConnectionId')
            .then(function (connectionId) {
                connectionId = connectionId;
                console.log(connectionId);
            });
    });

hideChat(1);

$('#prime').click(function () {
    toggleFab();
});

$("#dissmiss").on('click', function () {
    $('.prime').toggleClass('la-comments');
    $('.prime').toggleClass('la-times');
    $('.prime').toggleClass('is-active');
    $('.prime').toggleClass('is-visible');
    $('#prime').toggleClass('is-float');    
    $('.chat').toggleClass('is-visible');
    $('.fab').toggleClass('is-visible');
});


//function rendered() {
//    //Render complete
  
//}

//function startRender() {
//    //Rendering start
//    requestAnimationFrame(rendered);
//}

//function loaded() {
//    requestAnimationFrame(startRender);
//}


$("#fab_send").on("click", function (e) {
    e.preventDefault();
    var fd = new FormData();     
    var message = $("#chatSend").val();
    if (message != undefined && message != "") {
        var isImage = false;
        var fileName = null;       

        if (arrayFiles.length) {
            if (arrayFiles[0].fileInput.type == "image/jpeg" || arrayFiles[0].fileInput.type == "image/jpg" || arrayFiles[0].fileInput.type == "image/png" || arrayFiles[0].fileInput.type == "image/gif" || arrayFiles[0].fileInput.type == "image/bmp") {
                isImage = true;
            }
            fileName = arrayFiles[0].fileInput.name;
            fd.append("File", arrayFiles[0].fileInput);      
        } else {
            $('#chatSend').val("");
            fd.append("message", message);
        }
        $.ajax({
            type: "POST",
            url: `/chat/send`.proto().parseURL(),
            mimeType: "multipart/form-data",
            data: fd,
            contentType: false,
            dataType: 'json',
            cache: false,
            processData: false,
            beforeSend: function () {
                $("#deleteOutputImg").parent().addClass("m-loader");
                $("#deleteOutputImg").hide();
            },
            success: function (data) {
                //send message through HUB
                var div = MessageOut(data.text, isImage, fileName);
                $("#chat_converse").append(div);
                ScrollToLastMessage();
                var itemToSend = "";
                var typeItemToSend = 1;

                if (isImage) {
                    itemToSend += "<i class='la la-photo'></i>";
                    typeItemToSend = 2;
                }
                else if (fileName != null) {
                    itemToSend += "<i class='la la-paperclip'></i>";
                    typeItemToSend = 3;
                } else {
                    itemToSend += message;
                }
                connection.invoke("SendMessageToSupport", itemToSend, data.userId, data.fullName, data.text, typeItemToSend);
            },
            complete: function () {
                $("#deleteOutputImg").parent().removeClass("m-loader");
                $("#deleteOutputImg").show();
                $("#content-file").hide();
                if (isImage || fileName != null) {
                    $("#chatSend").parent().show();
                }
                arrayFiles = [];
                //if () {
                //    $("#chatSend").parent().show();
                //}
             
            }
        });

    } else {
        if (arrayFiles.length) {
            var isImage = false;
            var fileName = null;
            if (arrayFiles[0].fileInput.type == "image/jpeg" ||arrayFiles[0].fileInput.type == "image/jpg" || arrayFiles[0].fileInput.type == "image/png" || arrayFiles[0].fileInput.type == "image/gif" || arrayFiles[0].fileInput.type == "image/bmp") {
                isImage = true;
            }
            fileName = arrayFiles[0].fileInput.name;
            fd.append("File", arrayFiles[0].fileInput);
            $.ajax({
                type: "POST",
                url: `/chat/send`.proto().parseURL(),
                mimeType: "multipart/form-data",
                data: fd,
                contentType: false,
                dataType: 'json',
                cache: false,
                processData: false,
                beforeSend: function () {
                    $("#deleteOutputImg").parent().addClass("m-loader");
                    $("#deleteOutputImg").hide();
            },
            success: function (data) {
                //send message through HUB
                var div = MessageOut(data.text, isImage, fileName);
                $("#chat_converse").append(div);
                ScrollToLastMessage();
                var itemToSend = "";
                var typeItemToSend = 1;
                if (isImage) {
                    itemToSend += "<i class='la la-photo'></i>";
                    typeItemToSend = 2;
                }
                else {
                    itemToSend += "<i class='la la-paperclip'></i>";
                    typeItemToSend = 3;
                };
               

                connection.invoke("SendMessageToSupport", itemToSend, data.userId, data.fullName, data.text, typeItemToSend);
            },
            complete: function () {
                $("#deleteOutputImg").parent().removeClass("m-loader");
                $("#deleteOutputImg").show();
                $("#content-file").hide();
                if (isImage || fileName != null) {
                    $("#chatSend").parent().show();
                }
                arrayFiles = [];
            }
            });
        }
    }

});
function openFileDialog(accept, multy = false, callback) {
    var inputElement = document.createElement("input");
    inputElement.type = "file";
    inputElement.accept = accept; // Note Edge does not support this attribute
    if (multy) {
        inputElement.multiple = multy;
    }
    if (typeof callback === "function") {
        inputElement.addEventListener("change", callback);
    }
    inputElement.dispatchEvent(new MouseEvent("click"));
}

function getExtension(filename) {
    var parts = filename.split('.');
    return parts[parts.length - 1];
}

function fileDialogChanged(event) {
    arrayFiles = [];
    if ([...this.files].length) {
        [...this.files].forEach(file => {
            arrayFiles.push({ fileInput: file });
            console.log(arrayFiles);
            console.log(arrayFiles[0]);
        });
        $("#chatSend").parent().hide();

        var isImage = false;
        var ext = getExtension(arrayFiles[0].fileInput.name);
        var extensionToEvaluate = ext.toLowerCase();
        if (extensionToEvaluate == 'jpg' || extensionToEvaluate == 'png' || extensionToEvaluate == 'gif' || extensionToEvaluate == 'bmp') {
            isImage = true;         
        }
        var html = "";

        if (isImage) {        
            html += `<span id="deleteOutputImg" style="  float: right;   display:inline-block;  padding: 0px 5px; cursor:pointer;pointer-events: auto;  background:#ccc;">x</span>`;
            html += `<img id="outputImg" src="${window.URL.createObjectURL(arrayFiles[0].fileInput)}" style="height: 53px;" />`;            
            URL.revokeObjectURL(arrayFiles[0].fileInput);
        } else {            
            html += `<a href="#" style="white-space: pre-wrap; width: 100%;" class="m-portlet__nav-link m-dropdown__toggle btn btn--sm m-btn--pill btn-secondary m-btn m-btn--label-brand"><span id="deleteOutputImg" style="  float: right;   display:inline-block;  padding: 0px 5px; cursor:pointer;pointer-events: auto;  background:#ccc;">x</span>${arrayFiles[0].fileInput.name}  </a>`;
        }         
        $("#content-file div").html(html);
        $("#content-file div span").on('click', function () {
            arrayFiles = [];
            $("#content-file").hide();
            $("#chatSend").parent().show();
        });
        $("#content-file").show();
    } 
   
}



$("#fileIcon").on('click', function () {
    openFileDialog("text/plain,.pdf,image/*,video/*,audio/*,application/vnd.ms-excel,application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", false, fileDialogChanged);
});

function OpenImage(image) {
    //var newTab = window.open();
    //newTab.document.body.innerHTML = `<img src="${image}">`;
    $("#imgModal").modal('show');
    $("#imgSource").attr("src", image);
    //$("#imgModal").
};

function OpenUrl(url) {
    window.open(url, "_blank");
}
function MessageIn(message, isImage = false, fileName = null) {
    var tmp = "";

    if (!isImage) {
        if (fileName != undefined && fileName != null) {


            tmp += `<div class="chat_msg_item chat_msg_item_admin">
                        <div class="chat_avatar">
                            <img src="/images/demo/user.png" />
                        </div><a onclick="OpenUrl('${message}');" style="     color: black;      white-space: normal; width: 100%;"
                class="m-portlet__nav-link m-dropdown__toggle btn btn--sm m-btn--pill btn-secondary m-btn m-btn--label-brand">
                ${fileName}
            </a></div>`;   

       
            
        //</div>`;
        } else {
            tmp +=`<div class="chat_msg_item chat_msg_item_admin">
                        <div class="chat_avatar">
                            <img src="/images/demo/user.png" />
                        </div>${message}</div>`;   
           
        }
    } else {
        tmp += `<div class="chat_msg_item chat_msg_item_admin">
                        <div class="chat_avatar">
                            <img src="/images/demo/user.png" />
                        </div><a onclick="OpenImage('${message}'); "><img style="max-width:100px;cursor: zoom-in;pointer-events: auto;" src="${message}"/><a/></div>`;   
        
    }    
    return tmp;
};


    

function MessageOut(message, isImage = false, fileName = null) {
    var tmp = "";
    if (!isImage) {
        if (fileName != undefined && fileName != null) {
            tmp += `<div class="chat_msg_item chat_msg_item_user ">
            <a onclick="OpenUrl('${message}');" style="     color: black;    white-space: normal; width: 100%;"
                class="m-portlet__nav-link m-dropdown__toggle btn btn--sm m-btn--pill btn-secondary m-btn m-btn--label-brand">
                ${fileName}
            </a>
        </div>`;
        } else {
            tmp += `<div class="chat_msg_item chat_msg_item_user progress-bar">${message}</div>`;
        }
        
    } else {
        tmp += `<div class="chat_msg_item chat_msg_item_user">
                    <a onclick="OpenImage('${message}'); "><img style="max-width:100px;cursor: zoom-in;pointer-events: auto;" src="${message}"/><a/>
                </div>`
       
    }


    //if (message.includes("data:image/")) {
    //    finalmessage = `<a onclick="OpenImage('${message}'); "><img style="max-width:100px;cursor: zoom-in;" src="${message}"/><a/>`;
    //    message = finalmessage;
    //}

    //var 
    return tmp;
};

connection.on("ReceiveMessageFromSupport", function (message, isImage, typeItemToSend, fileName) {
    var div = MessageIn(message, isImage, fileName);
    $("#chat_converse").append(div);
    //ScrollToLastMessage();
});
//$('#chatSend').on('keyup', function (e) {
//    if (e.keyCode == 13) {
//        if ($(this).val() != "" && $(this).val() != "\n") {
//            $("#fab_send").click();
//            $('#chatSend').val("");
//        }
//    }
//});
//$('#chatSend').pastableTextarea().on({
//    'keyup': function (e) {
//        if (e.keyCode == 13 && $(this).val() != "" && $(this).val() != "\n") {
//            $("#fab_send").click();
//            $('#chatSend').val("");
//        }
//    },
//    'pasteImage': function (ev, data) {
//        $(".m-messenger__form-input").val(data.dataURL);
//        $("#chatSend").val(data.dataURL);
//        $("#fab_send").click();
//        $('#chatSend').val("");
//    }
//});
function ScrollToLastMessage() {
    //var height = 0;
    //$('#chat_converse > .chat_msg_item').each(function (i, value) {
    //    height += parseInt($(this).offset().top);
    //});

    //height += '';
    var obj = $('#chat_converse');
    obj.animate({ scrollTop: obj.prop("scrollHeight") });
}

function toggleFab() {
    $("#chat_converse").html("");
    $('.prime').toggleClass('la-comments');
    $('.prime').toggleClass('la-times');
    $('.prime').toggleClass('is-active');
    $('.prime').toggleClass('is-visible');
    $('#prime').toggleClass('is-float');
    $('.chat').toggleClass('is-visible');
    $('.fab').toggleClass('is-visible');
    if ($('.prime').hasClass('is-active')) {
        $.ajax({
            type: "GET",
            url: `/chat/get`.proto().parseURL(),
            success: function (data) {
                $.each(data, function (index, item) {
                    if (!item.isSend) {
                        var div = MessageIn(item.message,item.isImage,item.fileName);
                        $("#chat_converse").append(div);
                    } else {
                        var div = MessageOut(item.message, item.isImage, item.fileName);
                        $("#chat_converse").append(div);
                    }
                });
                ScrollToLastMessage();
            },
            error: function () {
                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
            },
            complete: function () {
                mApp.unblock("#chat_converse");
            }
        });
    }

}

function hideChat(hide) {
    $('#chat_converse').css('display', 'block');
    //$('#chat_body').css('display', 'none');
    //$('.chat_login').css('display', 'none');
}