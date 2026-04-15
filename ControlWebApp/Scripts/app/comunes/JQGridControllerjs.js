
JQGridController = {
    creaGridJSON: function (gridID, grdiDIV, pagerDIV, arrColumnas, arrColModel, sortName, sortOrder, dataURL, idioma,
        onSelectRowCallback, ondblClickRowCallback, beforeProcessingCallback, gridCompleteCallBack, owner, postdata, pageSize) {
        console.log("Controlador");
        var grid = $("#" + grdiDIV).jqGrid({
            owner: owner,
            ID: gridID,
            url: dataURL,
            postData: postdata,
            datatype: "json",
            mtype: "POST",
            colNames: arrColumnas,
            colModel: arrColModel,
            height: "auto",
            styleUI: "Bootstrap",
            pager: "#" + pagerDIV,
            shrinkToFit: true,
            forceFit: true,
            rowNum: pageSize,
            rowList: [pageSize],
            sortname: sortName,
            sortorder: sortOrder,
            loadonce: false,
            //navOptions: { reloadGridOptions: { fromServer: true } },
            viewrecords: true,
            gridview: true,
            autoencode: true,
            autowidth: true,
            caption: "",
            regional: "es",
            ondblClickRow: function (id) {
                ondblClickRowCallback(id, owner);
            },
            onSelectRow: function (id) {
                onSelectRowCallback(id, owner);
            },
            beforeProcessing: function (data) {
                beforeProcessingCallback(data, owner);
            },
            gridComplete: function () {
                gridCompleteCallBack(owner);
            }

        });

        return grid;
    }

}