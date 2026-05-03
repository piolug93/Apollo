function(task, responses) {
    if (task.status.includes("error")) {
        const combined = responses.reduce((prev, cur) => prev + cur, "");
        return { "plaintext": combined };
    } else if (responses.length > 0) {
        let result = {};
        try {
            result = JSON.parse(responses[responses.length - 1]);
        } catch (error) {
            console.log(error);
            const combined = responses.reduce((prev, cur) => prev + cur, "");
            return { "plaintext": combined };
        }

        if (result["mode"] === "discover") {
            let rows = [];
            let loadedCount = result["candidates"].filter(candidate => candidate["is_loaded"]).length;
            let allLoaded = result["candidates"].length > 0 && loadedCount === result["candidates"].length;
            let headers = [
                { "plaintext": "load", "type": "button", "cellStyle": {}, "width": 90, "disableSort": true },
                { "plaintext": "name", "type": "string", "cellStyle": {}, "fillWidth": true },
                { "plaintext": "loaded", "type": "string", "cellStyle": {}, "fillWidth": true },
                { "plaintext": "existing", "type": "number", "cellStyle": {}, "width": 100 },
            ];

            rows.push({
                "rowStyle": { "fontWeight": "bold", "opacity": allLoaded ? "0.55" : "1" },
                "load": {
                    "button": {
                        "name": "load all",
                        "type": "task",
                        "ui_feature": "load_injection_technique",
                        "disabled": allLoaded,
                        "parameters": {
                            "file_name": result["file_name"],
                            "file_id": result["file_id"],
                            "isolated": result["isolated"],
                            "discover_only": false,
                            "load_all": true,
                            "per_technique_domain": result["per_technique_domain"],
                            "techniques": []
                        },
                        "cellStyle": {}
                    }
                },
                "name": { "plaintext": "All techniques", "cellStyle": {} },
                "loaded": { "plaintext": loadedCount + "/" + result["candidates"].length, "cellStyle": {} },
                "existing": { "plaintext": result["candidates"].length, "cellStyle": {} },
            });

            for (let i = 0; i < result["candidates"].length; i++) {
                let candidate = result["candidates"][i];
                let isLoaded = candidate["is_loaded"] === true;
                rows.push({
                    "rowStyle": { "opacity": isLoaded ? "0.55" : "1" },
                    "load": {
                        "button": {
                            "name": isLoaded ? "loaded" : "load",
                            "type": "task",
                            "ui_feature": "load_injection_technique",
                            "disabled": isLoaded,
                            "parameters": {
                                "file_name": result["file_name"],
                                "file_id": result["file_id"],
                                "isolated": result["isolated"],
                                "discover_only": false,
                                "load_all": false,
                                "per_technique_domain": result["per_technique_domain"],
                                "techniques": [candidate["name"]]
                            },
                            "cellStyle": {}
                        }
                    },
                    "name": { "plaintext": candidate["name"], "cellStyle": {} },
                    "loaded": { "plaintext": isLoaded ? candidate["loaded_domain_name"] : "", "cellStyle": {} },
                    "existing": { "plaintext": candidate["existing_count"], "cellStyle": {} },
                });
            }

            return {
                "table": [{
                    "headers": headers,
                    "rows": rows,
                    "title": "Discovered Injection Techniques",
                }]
            };
        }

        if (result["mode"] === "load") {
            let rows = [];
            let headers = [
                { "plaintext": "set", "type": "button", "cellStyle": {}, "width": 90, "disableSort": true },
                { "plaintext": "name", "type": "string", "cellStyle": {}, "fillWidth": true },
                { "plaintext": "domain", "type": "string", "cellStyle": {}, "fillWidth": true },
                { "plaintext": "source", "type": "string", "cellStyle": {}, "width": 120 },
            ];

            for (let i = 0; i < result["loaded"].length; i++) {
                let info = result["loaded"][i];
                rows.push({
                    "rowStyle": {},
                    "set": {
                        "button": {
                            "name": "set",
                            "type": "task",
                            "ui_feature": "set_injection_technique",
                            "parameters": {
                                "id": info["id"],
                                "name": info["name"]
                            },
                            "cellStyle": {}
                        }
                    },
                    "name": { "plaintext": info["name"], "cellStyle": {} },
                    "domain": { "plaintext": info["domain_name"], "cellStyle": {} },
                    "source": { "plaintext": info["source"], "cellStyle": {} },
                });
            }

            return {
                "table": [{
                    "headers": headers,
                    "rows": rows,
                    "title": "Loaded Injection Techniques",
                }]
            };
        }

        return { "plaintext": responses.join("") };
    } else {
        return { "plaintext": "No response yet from agent..." };
    }
}
